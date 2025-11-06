let diffEditor;

export function setEditorContent(original, modified, language) {
    if (!diffEditor) {
        require(['vs/editor/editor.main'], function () {
            diffEditor = monaco.editor.createDiffEditor(document.getElementById('monaco-container'), {
                renderSideBySide: true,  // Side-by-side Git-style
                originalEditable: false,
                modifiedEditable: false,
                automaticLayout: true,
                fontSize: 14,
                wordWrap: 'on',
                minimap: { enabled: true },
                lineNumbers: 'on',
                lineNumbersMinChars: 3,
                renderLineHighlight: 'all',
                folding: true,
                glyphMargin: true,
                find: {
                    seedSearchStringFromSelection: 'always',
                    autoFindInSelection: 'multiline'
                },
                // Git-like diff enhancements
                hideUnchangedRegions: {
                    enabled: true  // Collapse unchanged blocks
                },
                renderIndicators: true,
                renderOverviewRuler: true,
                diffAlgorithm: 'advanced',  // Better word-level diffs
                diffCodeLens: true,
                ignoreTrimWhitespace: false,
                insertSpaces: true,
                theme: 'vs-dark',
                // Inline diff for word changes
                renderInlineDiff: true,
                scrollBeyondLastLine: false
            });

            // Custom Git-style gutter icons
            diffEditor.onDidUpdateDiff(() => {
                updateGutterIcons();
            });

            function updateGutterIcons() {
                const model = diffEditor.getModel();
                if (model) {
                    const originalModel = model.getOriginal();
                    const modifiedModel = model.getModified();
                    // Add Git-like + / - icons (simplified)
                    const decorations = [
                        // For modified (right side)
                        {
                            range: new monaco.Range(1, 1, modifiedModel.getLineCount(), 1),
                            options: {
                                isWholeLine: true,
                                className: 'git-diff-modified'
                            }
                        }
                    ];
                    diffEditor.createDecorationsCollection(decorations, []);
                }
            }

            setTimeout(() => diffEditor.focus(), 100);
        });
    } else {
        const model = diffEditor.getModel();
        if (model) {
            model.getOriginal().setValue(original);
            model.getModified().setValue(modified);
            monaco.editor.setModelLanguage(model.getOriginal(), language);
            monaco.editor.setModelLanguage(model.getModified(), language);
        } else {
            const originalModel = monaco.editor.createModel(original, language);
            const modifiedModel = monaco.editor.createModel(modified, language);
            diffEditor.setModel({
                original: originalModel,
                modified: modifiedModel
            });
        }
        setTimeout(() => diffEditor.focus(), 50);
    }
}

export function triggerFind() {
    if (diffEditor) {
        diffEditor.trigger('keyboard', 'actions.find', {});
    }
}

export function toggleInlineDiff() {
    if (diffEditor) {
        const config = diffEditor.getConfiguration();
        diffEditor.updateOptions({
            renderInlineDiff: !config.renderInlineDiff
        });
    }
}