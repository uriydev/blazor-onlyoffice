let currentEditor = null;

window.onlyOfficeInterop = {
    init: function (elementId, fileType, key, title, url, documentType, mode) {
        if (typeof DocsAPI === 'undefined') {
            console.error('OnlyOffice DocsAPI is not loaded');
            return false;
        }

        // Уничтожаем предыдущий редактор, если он есть
        this.dispose();

        const config = {
            document: {
                fileType: fileType,
                key: key,
                title: title,
                url: url
            },
            documentType: documentType || 'word',
            editorConfig: {
                mode: mode || 'view'
            },
            height: "100%",
            width: "100%"
        };

        try {
            currentEditor = new DocsAPI.DocEditor(elementId, config);
            return true;
        } catch (error) {
            console.error('Failed to initialize OnlyOffice editor:', error);
            return false;
        }
    },

    dispose: function () {
        if (currentEditor) {
            try {
                currentEditor.destroyEditor();
            } catch (error) {
                console.error('Failed to destroy editor:', error);
            }
            currentEditor = null;
        }
    },

    isApiLoaded: function () {
        return typeof DocsAPI !== 'undefined';
    }
};
