using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Game.Health;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.GameInput;
using MetroidDX.Game.UI;
using MetroidDX.Enemies;

namespace MetroidDX.Player.Health
{
    public class PlayerHealth : Health<int>, IFreezeable, IDataLoader
    {
        #region Properties
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Material freeze, defaultMaterial;
        [SerializeField] float invTime;
        [SerializeField] UnityEvent death;
        [SerializeField] UnityEvent<int, int> supplyTextChange;
        public int healthRound { get => eTanks + 1; }
        public int currentETanks { get; private set; }
        private int curHealth => (currentETanks + 1) * maxHealth - (maxHealth - health);
        public int healthDiff => healthRound * maxHealth - curHealth;
        public int eTanks { get; set; }
        public int eReserves { get; private set; }
        public int eMaxReserves { get; private set; }
        public bool hasHealth => curHealth > 0;
        private PlayerController player;
        private AudioSource audioPlayer;
        private PersistentData data;
        public AudioClip damageClip;
        public bool invulnerable { get; set; }
        public bool freezed { get; set; }
        private bool freezeInvulnerablility;
        private Coroutine healingCoroutine;
        public bool isFullHealth => (healthRound * health < healthRound * maxHealth);
        public bool unFreezing { get; set; }
        #endregion
        #region Unity Methods
        private void Start()
        {
            anim = GetComponentInChildren<Animator>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            rb2d = GetComponent<Rigidbody2D>();
            audioPlayer = GetComponent<AudioSource>();
            player = GetComponent<PlayerController>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.onHealthFlash += CrystalFlashHealth;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onHealthFlash -= CrystalFlashHealth;
        }
        #endregion
        #region Public Methods
        public void FreezeMe()
        {
            if (!freezeInvulnerablility)
            {
                CancelInvoke("Unfreeze");
                StopAllCoroutines();
                Invoke("Unfreeze", 4f);
                _renderer.material = freeze;
                player.Freeze(true);
                freezed = freezeInvulnerablility = true;
                StartCoroutine(FreezeVisualFeedBack());
            }
        }
        public void LoadDefaultData(BaseData baseData)
        {
            baseData.SetHealthData(this);
        }
        public void Unfreeze()
        {
            Invoke("CanBeFreeze", 2.5f);
            _renderer.material = defaultMaterial;
            player.Freeze(false);
            freezed = false;
        }
        public void LoadHealth(PersistentData data)
        {
            this.data = data;
            eTanks = data.totalETanks;
            currentETanks = data.currentETanks;
            health = data.health;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        public void AddEnergyReserve(int amount)
        {
            this.eReserves += amount;
            this.eMaxReserves += amount;
            supplyTextChange?.Invoke(this.eReserves, this.eMaxReserves);
        }
        public void ReserveHealing()
        {
            if (healingCoroutine == null && healthDiff > 0)
                healingCoroutine = StartCoroutine(nameof(Fill));
            else if (healingCoroutine != null)
            {
                StopCoroutine(healingCoroutine);
                healingCoroutine = null;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                if (!enemyHealth.inv.speedBooster && player.onSpeedBooster)
                    enemyHealth.Take(999);
            }
        }
        private IEnumerator Fill()
        {
            while (this.eReserves > 0 && healthDiff > 0)
            {
                Add(1);
                this.eReserves--;
                supplyTextChange?.Invoke(this.eReserves, this.eMaxReserves);
                yield return new WaitForSecondsRealtime(.035f);
            }
            healingCoroutine = null;
        }
        /// <summary>
        /// Adds a tank to the total tanks count and refill the player health
        /// </summary>
        public void FillHealth(int eTanks = 1)
        {
            this.eTanks += eTanks;
            this.health = maxHealth;
            currentETanks = this.eTanks;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        /// <summary>
        /// Sets damage to the player
        /// </summary>
        /// <param name="amount">amount of damage received</param>
        public override void Take(int amount)
        {
            if (!invulnerable)
            {
                invulnerable = true;
                SetDamage(amount);
            }
        }
        public void TakeConstantly(int damageAmount) => SetDamage(damageAmount);
        public void TakeByBurn(int damageAmount) => Damage(damageAmount, false);
        /// <summary>
        /// Adds health points to player health count
        /// </summary>
        /// <param name="amount">amount of health earned</param>
        public void Add(int amount)
        {
            health += amount;
            health = Mathf.Clamp(health, 0, maxHealth);
            if (health + amount > maxHealth && currentETanks < healthRound - 1)
            {
                int healthNext = health + amount - maxHealth;
                currentETanks++;
                health = healthNext;
            }
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }

        #endregion
        #region Private Methods
        private bool CrystalFlashHealth() => curHealth <= 50;
        private IEnumerator InvulnerableFeedback()
        {
            float time = 0;
            while (time < invTime)
            {
                _renderer.color = Color.red;
                yield return new WaitForSeconds(.1f);
                _renderer.color = Color.white;
                yield return new WaitForSeconds(.1f);
                time += .2f;
            }
            invulnerable = false;
            _renderer.color = Color.white;
            PlayerEvents.current.Vulnerable();
        }
        private void CanBeFreeze() => freezeInvulnerablility = false;
        public IEnumerator FreezeVisualFeedBack()
        {
            _renderer.color = _renderer.color.Default();
            yield return new WaitForSeconds(2f);
            while (freezed)
            {
                for (float i = 1; i >= 0.5f; i -= .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
                for (float i = 0.5f; i <= 1; i += .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
            }
        }
        public void ConstantDamage(RepeatedDamage r)
        {
            StartCoroutine(nameof(StartConstantDamage), r);
        }
        public void CancelDamage()
        {
            StopCoroutine(nameof(StartConstantDamage));
        }
        private IEnumerator StartConstantDamage(RepeatedDamage r)
        {
            int counter = 0;
            while (counter < r.rounds)
            {
                yield return new WaitForSeconds(r.rate);
                SetDamage(r.amount);
                counter++;
            }
        }
        private void SetDamage(int amount)
        {
            Damage(amount);
            StartCoroutine("InvulnerableFeedback");

            if (!audioPlayer.isPlaying)
            {
                audioPlayer.loop = false;
                audioPlayer.clip = damageClip;
                audioPlayer.Play();
            }
        }
        private void Damage(int amount, bool burnDamage = true)
        {
            if (skinSwapper.isUsingGravity && burnDamage)
                amount = (int)(amount * 0.75f);
            if (skinSwapper.isUsingVaria && !burnDamage)
                return;
            health -= amount;

            if (curHealth <= 0)
            {
                health = 0;
                death.Invoke();
                OnDeath();
                return;
            }
            else if (health + amount < amount && curHealth > 0)
            {
                currentETanks--;
                health = maxHealth - Mathf.Abs(health);
            }
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        private void OnDeath()
        {
            PlayerEvents.current.PlayerDeathStart();
            PlayerControllerInput.instance.Disable();
            Pause.current.Disable();
            HandCannonInput.instance.Disable();
            CancelInvoke();

            StopAllCoroutines();
            Time.timeScale = 0f;
            gameObject.SetActive(false);
        }
        public void SetFullCapacity()
        {
            this.health = maxHealth;
            currentETanks = eTanks;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }

        public override void SetDide(float side)
        {
        }
        #endregion
    }
    public class RepeatedDamage
    {
        public RepeatedDamage(int amount, int rounds, float rate)
        {
            this.amount = amount;
            this.rounds = rounds;
            this.rate = rate;
        }
        public int amount { get; private set; }
        public int rounds { get; private set; }
        public float rate { get; private set; }
    }
}