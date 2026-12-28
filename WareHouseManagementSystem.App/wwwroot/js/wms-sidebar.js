window.wmsSidebar = {
    getStorage: (key) => {
        try { return window.localStorage.getItem(key); } catch { return null; }
    },
    setStorage: (key, val) => {
        try { window.localStorage.setItem(key, val); } catch { }
    },
    setTheme: (isDark) => {
        const root = document.documentElement;
        if (isDark) {
            root.classList.add('dark');
            root.setAttribute('data-theme', 'dark');
        } else {
            root.classList.remove('dark');
            root.removeAttribute('data-theme');
        }
    },
    setBodyScrollLock: (locked) => {
        document.body.style.overflow = locked ? 'hidden' : '';
    },
    printWindow: () => {
        window.print();
    },
    downloadCsv: (filename, content) => {
        const blob = new Blob([content], { type: 'text/csv;charset=utf-8;' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }
};
