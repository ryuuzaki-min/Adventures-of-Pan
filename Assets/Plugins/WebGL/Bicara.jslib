mergeInto(LibraryManager.library, {
  KampungUcap: function (p) {
    var s = UTF8ToString(p);
    try {
      if (!window.speechSynthesis) return;
      var v = speechSynthesis.getVoices(), id = null;
      for (var i = 0; i < v.length; i++) if (/^(id|in)([-_]|$)/i.test(v[i].lang)) { id = v[i]; break; }
      // Tanpa suara Indonesia, narasi dimatikan supaya tidak dibaca dengan logat asing.
      if (v.length && !id) return;
      speechSynthesis.cancel();
      var u = new SpeechSynthesisUtterance(s);
      u.lang = 'id-ID'; u.rate = 0.92; if (id) u.voice = id;
      speechSynthesis.speak(u);
    } catch (e) {}
  },
  KampungDiam: function () { try { speechSynthesis.cancel(); } catch (e) {} }
});
