-- app-wide settings written by AxiCMD (e.g. category 'axicmd', type 'product', names 'accountname'/'reponame'/'gittoken'); username = who last changed it

-- after import of the a__ax tstruct (which creates the table): the id column and its unique keys.
-- Oracle has no UUID type, so id is a VARCHAR2(36) filled with a lower-case UUID text. Each step is skipped when it is
-- already there, so a re-run changes nothing.
<<
DECLARE
    v_exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_exists FROM user_tab_columns WHERE table_name = 'AXI_COMMAND_SETTINGS' AND column_name = 'ID';
    IF v_exists = 0 THEN
        EXECUTE IMMEDIATE q'[ALTER TABLE axi_command_settings ADD (id VARCHAR2(36) DEFAULT LOWER(REGEXP_REPLACE(RAWTOHEX(SYS_GUID()), '(.{8})(.{4})(.{4})(.{4})(.{12})', '\1-\2-\3-\4-\5')))]';
    END IF;
END;
>>

<<
DECLARE
    v_exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_exists FROM user_constraints WHERE constraint_name = 'UQ_AXI_COMMAND_SETTINGS';
    IF v_exists = 0 THEN
        EXECUTE IMMEDIATE q'[ALTER TABLE axi_command_settings ADD CONSTRAINT uq_axi_command_settings UNIQUE (propertycategory,propertytype,propertyname)]';
    END IF;
END;
>>

<<
DECLARE
    v_exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_exists FROM user_constraints WHERE constraint_name = 'UQ_ID_UUID';
    IF v_exists = 0 THEN
        EXECUTE IMMEDIATE q'[ALTER TABLE axi_command_settings ADD CONSTRAINT uq_id_uuid UNIQUE (id)]';
    END IF;
END;
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1059110000003, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 10:06:56', 'admin', TIMESTAMP '2026-11-25 10:06:56', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'product', 'accountname', 'Agileaxpert', '37464dfe-c04f-4c0c-9ee8-c3462d51914c', 'axicmdproductaccountname')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1059220000000, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 10:12:50', 'admin', TIMESTAMP '2026-11-25 10:12:50', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'product', 'reponame', 'AxiProductVersions', '02f6b407-7179-4c15-a33a-bdea9ba6f496', 'axicmdproductreponame')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1059330000000, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 10:13:32', 'admin', TIMESTAMP '2026-11-25 10:13:32', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'product', 'gittoken', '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', '8e3e888e-e73b-4201-9798-6cb3c07f28b8', 'axicmdproductgittoken')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061440000007, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:51:18', 'admin', TIMESTAMP '2026-11-25 15:51:18', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'plugin', 'accountname', 'Agileaxpert', '0e156ace-ab17-4f55-ad17-1e1bb6b52d08', 'axicmdpluginaccountname')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061550000019, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:51:52', 'admin', TIMESTAMP '2026-11-25 15:51:52', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'plugin', 'reponame', 'AxiPlugins', '6fce2ec5-d512-4abb-b46e-7410fb13e81a', 'axicmdpluginreponame')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061660000000, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:52:43', 'admin', TIMESTAMP '2026-11-25 15:52:43', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'plugin', 'gittoken', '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', '53c96360-b8ef-4468-9cea-0a1b55e3a6dd', 'axicmdplugingittoken')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061770000001, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:52:56', 'admin', TIMESTAMP '2026-11-25 15:52:56', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'changerequest', 'gittoken', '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', '62c95ae8-7d35-468d-8695-49d493104f0d', 'axicmdchangerequestgittoken')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061880000001, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:53:18', 'admin', TIMESTAMP '2026-11-25 15:53:18', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'changerequest', 'reponame', 'AxiChangeRequests', '24973e62-26fc-4700-8368-da6587d33a5d', 'axicmdchangerequestreponame')
>>

<<
INSERT INTO axi_command_settings
(axi_command_settingsid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, propertycategory, propertytype, propertyname, propertyvalue, id, dupchk)
VALUES(1061990000002, 'F', 0, NULL, 'admin', TIMESTAMP '2026-11-25 15:53:33', 'admin', TIMESTAMP '2026-11-25 15:53:33', NULL, 1, 1, NULL, NULL, NULL, 'axicmd', 'changerequest', 'accountname', 'Agileaxpert', '239952d5-deeb-4e6c-ab94-6e2dccef2dd8', 'axicmdchangerequestaccountname')
>>

