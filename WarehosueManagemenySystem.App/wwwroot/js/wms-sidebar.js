window.wmsSidebar = {
    getStorage: function (key) {
        try {
            return window.localStorage.getItem(key);
        } catch {
            return null;
        }
    },
    setStorage: function (key, value) {
        try {
            window.localStorage.setItem(key, value);
        } catch {
            // Ignore storage quota/privacy errors
        }
    },
    setTheme: function (isDark) {
        document.documentElement.setAttribute("data-theme", isDark ? "dark" : "light");
    },
    setBodyScrollLock: function (locked) {
        document.body.style.overflow = locked ? "hidden" : "";
    }
};
