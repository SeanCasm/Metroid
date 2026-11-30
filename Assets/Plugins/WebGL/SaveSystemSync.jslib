mergeInto(LibraryManager.library, {
  // Writes Unity's in-memory file system (Application.persistentDataPath) to IndexedDB.
  SyncSaveFiles: function () {
    FS.syncfs(false, function (err) {
      if (err) console.error("SaveSystem: failed to persist save files", err);
    });
  }
});
