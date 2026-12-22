//<Module>  CK Editor on TextAreas  </Module>
//<Author>  Prashik  </Author>
//<Description> New CK Editor module with Normal(rtf_) and Minimal(rtfm_) Rich Text Box input support </Description>
(function () {
    if (!window.CKEDITOR || CKEDITOR._axImageDialogConfigured) {
        return;
    }

    CKEDITOR._axImageDialogConfigured = true;
    CKEDITOR.on('dialogDefinition', function (event) {
        if (event.data.name !== 'image') {
            return;
        }

        var definition = event.data.definition;
        var infoTab = definition.contents.find(function (tab) { return tab.id === 'info'; });
        if (!infoTab) {
            return;
        }

        var urlRow;
        function visit(elements, parent) {
            elements.forEach(function (element) {
                if (element.id === 'txtAlt') {
                    element.hidden = true;
                }
                if (element.id === 'txtUrl') {
                    urlRow = parent;
                    element.validate = function () {
                        if (CKEDITOR.tools.trim(this.getValue() || '')) {
                            return true;
                        }

                        alert('No image was uploaded. Select a valid image and click "Send it to the Server", or click Cancel to close.');
                        return false;
                    };
                }
                if (element.children) {
                    visit(element.children, element);
                }
            });
        }
        visit(infoTab.elements, null);
        if (urlRow) {
            urlRow.hidden = true;
        }
        var existingOnShow = definition.onShow;
        definition.onShow = function () {
            if (existingOnShow) {
                existingOnShow.apply(this, arguments);
            }

            ['txtUrl', 'txtAlt'].forEach(function (elementId) {
                var contentElement = this.getContentElement('info', elementId);
                if (!contentElement) {
                    return;
                }

                var row = contentElement.getElement().getAscendant('tr', true);
                if (row) {
                    row.hide();
                }
            }, this);

            var uploadField = this.getContentElement('Upload', 'upload');
            var uploadInput = uploadField && uploadField.getInputElement();
            if (uploadInput) {
                var input = uploadInput.$;
                input.setAttribute('accept', '.jpg,.jpeg,.png,.gif,.bmp,image/jpeg,image/png,image/gif,image/bmp');
                if (!input._axImageTypeValidationBound) {
                    input._axImageTypeValidationBound = true;
                    uploadInput.on('change', function (event) {
                        var file = event.data.$.target.files && event.data.$.target.files[0];
                        if (!file) {
                            return;
                        }

                        if (file.size <= 0 || file.size > 1000000) {
                            alert('Select an image no larger than 1 MB.');
                            input.value = '';
                            return;
                        }

                        var extension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();
                        if (['.jpg', '.jpeg', '.png', '.gif', '.bmp'].indexOf(extension) === -1) {
                            alert('Invalid image file extension.');
                            input.value = '';
                            return;
                        }

                        var reader = new FileReader();
                        reader.onload = function () {
                            if (!input.files || input.files[0] !== file) {
                                return;
                            }

                            var bytes = new Uint8Array(reader.result);
                            var isJpeg = (extension === '.jpg' || extension === '.jpeg') &&
                                bytes.length >= 3 && bytes[0] === 0xff && bytes[1] === 0xd8 && bytes[2] === 0xff;
                            var isPng = extension === '.png' && bytes.length >= 8 &&
                                bytes[0] === 0x89 && bytes[1] === 0x50 && bytes[2] === 0x4e && bytes[3] === 0x47 &&
                                bytes[4] === 0x0d && bytes[5] === 0x0a && bytes[6] === 0x1a && bytes[7] === 0x0a;
                            var isGif = extension === '.gif' && bytes.length >= 6 &&
                                bytes[0] === 0x47 && bytes[1] === 0x49 && bytes[2] === 0x46 &&
                                bytes[3] === 0x38 && (bytes[4] === 0x37 || bytes[4] === 0x39) && bytes[5] === 0x61;
                            var isBmp = extension === '.bmp' && bytes.length >= 2 &&
                                bytes[0] === 0x42 && bytes[1] === 0x4d;

                            if (!isJpeg && !isPng && !isGif && !isBmp) {
                                alert('Invalid image file.');
                                input.value = '';
                            }
                        };
                        reader.onerror = function () {
                            if (!input.files || input.files[0] !== file) {
                                return;
                            }

                            alert('Invalid image file.');
                            input.value = '';
                        };
                        reader.readAsArrayBuffer(file.slice(0, 8));
                    });
                }
            }
        };
        var existingOnOk = definition.onOk;
        definition.onOk = function () {
            if (!CKEDITOR.tools.trim(this.getValueOf('info', 'txtUrl') || '')) {
                alert('No image was uploaded. Select a valid image and click "Send it to the Server", or click Cancel to close.');
                return false;
            }

            if (existingOnOk) {
                return existingOnOk.apply(this, arguments);
            }
        };
    });
})();

function allRtfTextAreas() {
    var A = document.getElementsByTagName('textarea');
    var url = location.origin + location.pathname.substr(0, location.pathname.indexOf('aspx'));
    for (var B = 0; B < A.length; B++) {
        let config = null;
        function addCollapseFeature(editor) {
            editor._axToolbarCollapseEnabled = true;
            var toolbar = editor.container.findOne('.cke_top');
            function notifyLayoutChanged() {
                editor._axToolbarLayoutReady = true;
                editor.fire("axToolbarLayoutChanged");
            }
            function applyCollapse() {
                var toolbox = toolbar.findOne('.cke_toolbox');
                if (!toolbox) {
                    notifyLayoutChanged();
                    return;
                }
                toolbar.removeStyle('height');
                toolbar.removeStyle('overflow');
                var oldBtn = toolbar.findOne('.cke_collapse_btn');
                if (oldBtn) oldBtn.remove();
                var rows = toolbox.find('.cke_toolbar');
                if (!rows || rows.count() === 0) {
                    notifyLayoutChanged();
                    return;
                }
                var isWrapped = false;
                var firstTop = rows.getItem(0).$.offsetTop;
                for (var i = 1; i < rows.count(); i++) {
                    if (rows.getItem(i).$.offsetTop > firstTop) {
                        isWrapped = true;
                        break;
                    }
                }
                if (!isWrapped) {
                    notifyLayoutChanged();
                    return;
                }
                var firstRowHeight = rows.getItem(0).$.offsetHeight;
                toolbar.setStyle('position', 'relative');
                toolbar.setStyle('height', firstRowHeight + 'px');
                toolbar.setStyle('overflow', 'hidden');
                toolbar.setStyle('padding-right', '30px');
                var toggleBtn = CKEDITOR.dom.element.createFromHtml(
                    '<span class="cke_collapse_btn" style="position:absolute;right:8px;top:6px;cursor:pointer;color:#007bff;font-weight:bold;">[+]</span>'
                );
                var expanded = false;
                toggleBtn.on('click', function () {
                    if (expanded) {
                        toolbar.setStyle('height', firstRowHeight + 'px');
                        toolbar.setStyle('overflow', 'hidden');
                        toggleBtn.setText('[+]');
                    } else {
                        toolbar.removeStyle('height');
                        toolbar.removeStyle('overflow');
                        toggleBtn.setText('[-]');
                    }
                    expanded = !expanded;
                    notifyLayoutChanged();
                });
                toolbar.append(toggleBtn);
                notifyLayoutChanged();
            }
            setTimeout(applyCollapse, 100);
            window.addEventListener('resize', function () {
                applyCollapse();
            });
        }
        if (A[B].id.startsWith("rtf_") || GetDWBFieldType(GetFieldsName(A[B].id)) == "Rich Text") {
            config = {
                toolbar: [
                    { name: 'document', items: ['Source'] },
                    { name: 'clipboard', items: ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
                    { name: 'editing', items: ['SpellChecker', 'Scayt'] },
                    { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Subscript', 'Superscript', '-', 'RemoveFormat'] },
                    { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
                    { name: 'insert', items: ['Table', 'HorizontalRule', 'SpecialChar'] },
                    { name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },
                    { name: 'colors', items: ['TextColor'] },
                    { name: 'tools', items: ['Maximize', 'Image'] }
                ],
                removeDialogTabs: 'image:advanced;link:advanced',
                filebrowserUploadUrl: url + '/ckImgUpload.ashx',
                filebrowserImageUploadUrl: url + '/ckImgUpload.ashx?transId=' + transid + '&fldName=' + A[B].id,
                filebrowserFlashUploadUrl: url + '/ckImgUpload.ashx',
                filebrowserUploadMethod: 'form',
                enterMode: CKEDITOR.ENTER_BR,
                image_previewText: ' ',
                tabSpaces: 0,
                width: '100%',
                on: {
                    instanceReady: function (evt) {
                        addCollapseFeature(evt.editor);
                    }
                }
            };
        }
        else if (A[B].id.startsWith("rtfm_")) {
            config = {
                toolbar: [
                    { name: 'document', items: ['Source', '-', 'NewPage', 'Preview', '-', 'Templates'] },
                    ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'],
                    { name: 'basicstyles', items: ['Bold', 'Italic'] }
                ],
                enterMode: CKEDITOR.ENTER_BR,
                tabSpaces: 0,
                width: '100%'
            };
        }
        else if (A[B].id.startsWith("fr_rtf_")) {
            config = {
                toolbar: [
                    { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript'] },
                    { name: 'colors', items: ['TextColor'] },
                    ['Cut', 'Copy', 'Paste', '-', 'Undo', 'Redo'],
                    { name: 'document', items: ['NewPage', 'Preview', '-', 'Source'] }
                ],
                enterMode: CKEDITOR.ENTER_BR,
                coreStyles_bold: { element: 'b', overrides: 'strong' },
                coreStyles_strike: { element: 'strike', overrides: 's' },
                coreStyles_italic: { element: 'i', overrides: 'em' },
                colorButton_foreStyle: { element: 'font', attributes: { 'color': '#(color)' } },
                autoParagraph: false,
                entities: false,
                basicEntities: false,
                tabSpaces: 0,
                width: '100%'
            };
        }
        if (config) {
            CKEDITOR.replace(A[B], config).on("blur", function () { ShowdivContentCK(this, true); });
        }
    }
}

// Same function but it will called only for tabbed DC's
function allRtfTextAreasTab(tabNo) {
    var divID = "divDc" + tabNo;
    if (document.getElementById(divID) != null) {
        var url = location.origin + location.pathname.substr(0, location.pathname.indexOf('aspx'));
        var A = document.getElementById(divID).getElementsByTagName('textarea');
        function addCollapseFeature(editor) {
            if (editor.status !== "ready") {
                editor.once("instanceReady", function () {
                    addCollapseFeature(editor);
                });
                return;
            }

            if (editor._axToolbarCollapseEnabled && editor._axApplyToolbarCollapse) {
                setTimeout(editor._axApplyToolbarCollapse, 100);
                return;
            }

            editor._axToolbarCollapseEnabled = true;
            var toolbar = editor.container.findOne('.cke_top');
            function notifyLayoutChanged() {
                editor._axToolbarLayoutReady = true;
                editor.fire("axToolbarLayoutChanged");
            }
            function applyCollapse() {
                var toolbox = toolbar.findOne('.cke_toolbox');
                if (!toolbox) {
                    notifyLayoutChanged();
                    return;
                }
                toolbar.removeStyle('height');
                toolbar.removeStyle('overflow');
                var oldBtn = toolbar.findOne('.cke_collapse_btn');
                if (oldBtn) oldBtn.remove();
                var rows = toolbox.find('.cke_toolbar');
                if (!rows || rows.count() === 0) {
                    notifyLayoutChanged();
                    return;
                }
                var isWrapped = false;
                var firstTop = rows.getItem(0).$.offsetTop;
                for (var i = 1; i < rows.count(); i++) {
                    if (rows.getItem(i).$.offsetTop > firstTop) {
                        isWrapped = true;
                        break;
                    }
                }
                if (!isWrapped) {
                    notifyLayoutChanged();
                    return;
                }
                var firstRowHeight = rows.getItem(0).$.offsetHeight;
                toolbar.setStyle('position', 'relative');
                toolbar.setStyle('height', firstRowHeight + 'px');
                toolbar.setStyle('overflow', 'hidden');
                toolbar.setStyle('padding-right', '30px');
                var toggleBtn = CKEDITOR.dom.element.createFromHtml(
                    '<span class="cke_collapse_btn" style="position:absolute;right:8px;top:6px;cursor:pointer;color:#007bff;font-weight:bold;">[+]</span>'
                );
                var expanded = false;
                toggleBtn.on('click', function () {
                    if (expanded) {
                        toolbar.setStyle('height', firstRowHeight + 'px');
                        toolbar.setStyle('overflow', 'hidden');
                        toggleBtn.setText('[+]');
                    } else {
                        toolbar.removeStyle('height');
                        toolbar.removeStyle('overflow');
                        toggleBtn.setText('[-]');
                    }
                    expanded = !expanded;
                    notifyLayoutChanged();
                });
                toolbar.append(toggleBtn);
                notifyLayoutChanged();
            }
            editor._axApplyToolbarCollapse = applyCollapse;
            setTimeout(applyCollapse, 100);
            window.addEventListener('resize', function () {
                applyCollapse();
            });
        }
        for (var B = 0; B < A.length; B++) {
            let config = null;
            var enableToolbarCollapse = false;
            if (A[B].id.startsWith("rtf_") || GetDWBFieldType(GetFieldsName(A[B].id)) == "Rich Text") {
                enableToolbarCollapse = true;
                config = {
                    toolbar: [
                        { name: 'document', items: ['Source'] },
                        { name: 'clipboard', items: ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
                        { name: 'editing', items: ['SpellChecker', 'Scayt'] },
                        { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Subscript', 'Superscript', '-', 'RemoveFormat'] },
                        { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
                        { name: 'insert', items: ['Table', 'HorizontalRule', 'SpecialChar'] },
                        { name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },
                        { name: 'colors', items: ['TextColor'] },
                        { name: 'tools', items: ['Maximize', 'Image'] }
                    ],
                    removeDialogTabs: 'image:advanced;link:advanced',
                    filebrowserUploadUrl: url + '/ckImgUpload.ashx',
                    filebrowserImageUploadUrl: url + '/ckImgUpload.ashx?transId=' + transid + '&fldName=' + A[B].id,
                    filebrowserFlashUploadUrl: url + '/ckImgUpload.ashx',
                    filebrowserUploadMethod: 'form',
                    enterMode: CKEDITOR.ENTER_BR,
                    image_previewText: ' ',
                    tabSpaces: 0,
                    width: '100%',
                    on: {
                        instanceReady: function (evt) {
                            addCollapseFeature(evt.editor);
                        }
                    }
                };
            }
            else if (A[B].id.startsWith("rtfm_")) {
                config = {
                    toolbar: [
                        { name: 'document', items: ['Source', '-', 'NewPage', 'Preview', '-', 'Templates'] },
                        ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'],
                        { name: 'basicstyles', items: ['Bold', 'Italic'] }
                    ],
                    enterMode: CKEDITOR.ENTER_BR,
                    tabSpaces: 0,
                    width: '100%'
                };
            }
            else if (A[B].id.startsWith("fr_rtf_")) {
                config = {
                    toolbar: [
                        { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript'] },
                        { name: 'colors', items: ['TextColor'] },
                        ['Cut', 'Copy', 'Paste', '-', 'Undo', 'Redo'],
                        { name: 'document', items: ['NewPage', 'Preview', '-', 'Source'] }
                    ],
                    enterMode: CKEDITOR.ENTER_BR,
                    coreStyles_bold: { element: 'b', overrides: 'strong' },
                    coreStyles_strike: { element: 'strike', overrides: 's' },
                    coreStyles_italic: { element: 'i', overrides: 'em' },
                    colorButton_foreStyle: { element: 'font', attributes: { 'color': '#(color)' } },
                    autoParagraph: false,
                    entities: false,
                    basicEntities: false,
                    tabSpaces: 0,
                    width: '100%'
                };
            }
            if (config) {
                var existingEditor = CKEDITOR.instances[A[B].id];
                if (typeof existingEditor == "undefined") {
                    CKEDITOR.replace(A[B], config).on("blur", function () { ShowdivContentCK(this, true); });
                } else if (enableToolbarCollapse) {
                    addCollapseFeature(existingEditor);
                }
            }
        }
    }
}