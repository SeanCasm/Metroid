using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using MetroidDX.Game;
using MetroidDX.Player;
using MetroidDX.Events;
using MetroidDX.Data;

namespace MetroidDX.Enemies
{
    public class EnemyHealth : Health<float>, IFreezeable, IBurnable, IInvulnerable
    {
        [SerializeField] InvulnerableFields invOnFreeze;
        [SerializeField] bool respawn = true;
        [Header("Drop settings")]
        [SerializeField] bool dropeable = true;
        [SerializeField] DropProbs dropProbs;
        [Header("Misc")]
        [SerializeField] UnityEvent<bool> onFreeze;
        [SerializeField] Material freeze;
        [SerializeField] Collider2D rigidCol;
        [SerializeField, Range(0f, 1f)] float stunProb;
        public Action OnDamage;
        public Action<float> OnSideDamage;
        public int collideDamage;
        private Behaviour[] components;
        protected Collider2D hurtbox;
        protected Material dissolve;
        private int id;
        public bool unFreezing { get; set; }
        public bool freezed { get; set; }
        public Dictionary<string, bool> DefaultInvulnerabilities => defaultInv;
        private Dictionary<string, bool> defaultInv = new();
        private Dictionary<int, Burn> burnCoroutines = new();
        private bool isInside;
        private Collider2D playerBox;

        #region Unity methods
        protected void Start()
        {
            id = transform.parent.GetHashCode();
            if (RuntimeData.instance.HasEnemy(id))
                Destroy(gameObject);

            audioSource = GetComponent<AudioSource>();
            components = transform.parent.gameObject.GetComponents<Behaviour>();
            maxHealth = health;
            AddDefaultInv2Dictionary();
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnVulnerable += CheckIfCollided;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnVulnerable -= CheckIfCollided;
        }
        private void Awake()
        {
            _renderer = GetComponentInParent<SpriteRenderer>();
            dissolve = _renderer.material;
            rb2d = GetComponentInParent<Rigidbody2D>();
            hurtbox = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag) && !freezed)
            {
                if (collideDamage > 0)
                {
                    PlayerKnockBack playerKnockBack = other.GetComponent<PlayerKnockBack>();
                    playerKnockBack.TryHitPlayer(collideDamage, transform.position.x, inv, stunProb);
                }
                playerBox = other;
                isInside = true;
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !freezed)
            {
                playerBox = null;
                isInside = false;
            }
        }
        #endregion

        public void AddDefaultInv2Dictionary()
        {
            defaultInv = new Dictionary<string, bool>()
            {
                {nameof(inv.missiles),inv.missiles},
                {nameof(inv.supers),inv.supers},
                {nameof(inv.beams),inv.beams},
                {nameof(inv.bombs),inv.bombs},
                {nameof(inv.charge),inv.charge},
                {nameof(inv.plasma),inv.plasma},
                {nameof(inv.powerBombs),inv.powerBombs}
            };
        }
        public void SetFreezedInv()
        {
            inv.missiles = invOnFreeze.missiles;
            inv.powerBombs = invOnFreeze.powerBombs;
            inv.beams = invOnFreeze.beams;
            inv.charge = invOnFreeze.charge;
            inv.plasma = invOnFreeze.plasma;
            inv.supers = invOnFreeze.supers;
            inv.bombs = invOnFreeze.bombs;
        }
        public void SetDefaultInvulnerabilities()
        {
            inv.missiles = defaultInv[nameof(inv.missiles)];
            inv.powerBombs = defaultInv[nameof(inv.powerBombs)];
            inv.beams = defaultInv[nameof(inv.beams)];
            inv.charge = defaultInv[nameof(inv.charge)];
            inv.plasma = defaultInv[nameof(inv.plasma)];
            inv.supers = defaultInv[nameof(inv.supers)];
            inv.bombs = defaultInv[nameof(inv.bombs)];
        }
        public void FreezeMe()
        {
            if (health <= 0 || (freezed && !unFreezing))
            {
                return;
            }
            onFreeze.Invoke(true);
            CancelInvoke();
            StopAllCoroutines();
            SetFreezedInv();
            _renderer.color.SetColorRGB(1);
            if (rigidCol) rigidCol.enabled = false;
            freezed = true;
            unFreezing = false;
            _renderer.material = freeze;
            rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
            Utilities.SetBehaviours(components, false);
            Physics2D.IgnoreLayerCollision(8, 9, false);
            StartCoroutine(nameof(FreezeVisualFeedBack));
        }

        public void Unfreeze()
        {
            onFreeze?.Invoke(false);
            if (rigidCol) rigidCol.enabled = true;
            hurtbox.enabled = false;
            Utilities.SetBehaviours(components, true);
            _renderer.material = dissolve;
            rb2d.constraints = RigidbodyConstraints2D.None;
            rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
            Physics2D.IgnoreLayerCollision(8, 9, true);
            unFreezing = freezed = false;
            hurtbox.enabled = true;
            SetDefaultInvulnerabilities();
        }
        public override void Take(float amount)
        {
            if (health <= 0)
                return;
            health -= amount;
            OnDamage?.Invoke();
            if (audioSource.clip != null && !audioSource.isPlaying)
                audioSource.Play();
            if (health <= 0)
            {
                hurtbox.enabled = false;
                rb2d.velocity = Vector2.zero;
                StopAllCoroutines();
                DeathAction();
            }
            else StartCoroutine(VisualFeedBack());
        }
        #region Private methods
        private void CheckIfCollided()
        {
            if (isInside)
                OnTriggerEnter2D(playerBox);
        }
        protected virtual void DeathAction()
        {
            StartCoroutine(nameof(Dissolve));
        }

        IEnumerator Dissolve()
        {
            float fade = 1;
            _renderer.material = dissolve;
            Drop();
            Utilities.SetBehaviours(components, false);
            while (fade > 0)
            {
                dissolve.SetFloat("_Fade", fade -= Time.deltaTime);
                yield return null;
            }
            OnDeath?.Invoke();
            DestroyOnDeath();
        }
        protected void Drop()
        {
            if (dropeable)
                DropManager.instance.TryToDrop(hurtbox.bounds.center, dropProbs);
        }
        private void DestroyOnDeath()
        {
            if (!respawn)
                RuntimeData.instance.AddEnemy(id);
            Destroy(gameObject.GetParent());
        }
        private IEnumerator VisualFeedBack()
        {
            _renderer.color = Color.red;
            yield return new WaitForSecondsRealtime(0.1f);
            _renderer.color = Color.white;
        }
        public IEnumerator FreezeVisualFeedBack()
        {
            _renderer.color = _renderer.color.Default();
            yield return new WaitForSeconds(2f);
            float time = 0;
            unFreezing = true;
            while (time <= 4)
            {
                for (float i = 1; i >= 0.5f; i -= .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(.05f);
                    time += .05f;
                }
                for (float i = 0.5f; i <= 1; i += .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(.05f);
                    time += .05f;
                }
            }
            Unfreeze();
        }

        public override void SetDide(float side)
        {
            if (!freezed)
            {
                OnSideDamage?.Invoke(side);
                side = 0;
            }
        }

        public IEnumerator HitByBurn(int amount, float rate, int originId, float time = 999)
        {
            float elapsedTime = 0;
            while (elapsedTime <= time)
            {
                Take(amount);
                yield return new WaitForSeconds(rate);
                elapsedTime += rate;
                if (!audioSource.isPlaying)
                    audioSource.Play();
            }
            burnCoroutines.Remove(originId);
        }

        public bool TakeByBurn(int amount, float rate, Burn burnClass, float time = 999)
        {
            switch (burnClass.burnType)
            {
                case BurnType.Another:
                    break;
                case BurnType.Laser:
                    if (!inv.laser)
                    {
                        AddBurnCoroutine();
                        return true;
                    }
                    break;
                case BurnType.Lava:
                    AddBurnCoroutine();
                    return true;
            }
            return false;

            void AddBurnCoroutine()
            {
                int originId = burnClass.originId;
                burnClass.BurnCoroutineAssociated = StartCoroutine(HitByBurn(amount, rate, originId, time));
                burnCoroutines.Add(burnClass.originId, burnClass);
            }
        }

        public void StopBurn(int id)
        {
            if (burnCoroutines.ContainsKey(id))
            {
                StopCoroutine(burnCoroutines[id].BurnCoroutineAssociated);
                burnCoroutines.Remove(id);
            }
        }
        #endregion
    }
}