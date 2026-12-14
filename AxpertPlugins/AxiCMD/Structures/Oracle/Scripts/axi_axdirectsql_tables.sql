<<
DELETE FROM axdirectsql where sqlname = 'ds_smartlist_ads_metadata'
>>

<<
DELETE FROM axdirectsql where sqlname = 'ds_smartlist_filters'
>>

<<
DELETE FROM axdirectsql where sqlname = 'ds_getsmartlists'
>>

<<
DELETE FROM axdirectsql where sqlname = 'Axi_metadata_struct_obj'
>>

<<
DELETE FROM axdirectsql where sqlname = 'Axi_getmetadata'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_formnotifylist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_pegnotifylist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_publishapi'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_servernamelist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_usergrouplist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'Text_Field_Intelligence'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_apinameslist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_cardlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_customtype'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_dimensionlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_emaildef'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_firesql'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_inbound'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_jobs'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_outbound'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_adsfilteroperators'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_language'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_nongridfieldlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_peglist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_primaryfieldlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_resposibilitylist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_rolelist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_rulenameslist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_schedulenotifylist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_setfieldlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_structlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_structmetalist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_tabledesc'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_useractivation'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_userlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_userpwd'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_actorlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_adscolumnlist'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_newsandannounce'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_getstructsdata'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_userlicactivation'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_installed_products'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_installed_products_log'
>>

<<
DELETE FROM axdirectsql where sqlname = 'axi_existing_structures'
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990040
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990041
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990042
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990043
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990044
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990045
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990046
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990047
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990048
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990049
>>

<<
DELETE FROM axdirectsql where axdirectsqlid = 99999999990050
>>

DELETE FROM axdirectsql where sqlname = 'axi_smartviewlist'


<<
CREATE TABLE axdirectsql (
    axdirectsqlid NUMBER(16) NOT NULL,
    cancel VARCHAR2(1) NULL,
    sourceid NUMBER(16) NULL,
    mapname VARCHAR2(20) NULL,
    username VARCHAR2(50) NULL,
    modifiedon TIMESTAMP NULL,
    createdby VARCHAR2(50) NULL,
    createdon TIMESTAMP NULL,
    wkid VARCHAR2(15) NULL,
    app_level NUMBER(3) NULL,
    app_desc NUMBER(1) NULL,
    app_slevel NUMBER(3) NULL,
    cancelremarks VARCHAR2(150) NULL,
    wfroles VARCHAR2(250) NULL,
    sqlname VARCHAR2(50) NULL,
    ddldatatype VARCHAR2(20) NULL,
    sqlsrc VARCHAR2(30) NULL,
    sqlsrccnd NUMBER(10) NULL,
    sqltext CLOB NULL,
    paramcal VARCHAR2(200) NULL,
    sqlparams VARCHAR2(2000) NULL,
    accessstring VARCHAR2(500) NULL,
    groupname VARCHAR2(50) NULL,
    sqlquerycols VARCHAR2(4000) NULL,
    cachedata VARCHAR2(1) NULL,
    cacheinterval VARCHAR2(10) NULL,
    encryptedflds VARCHAR2(4000) NULL,
    adsdesc CLOB NULL,
    CONSTRAINT aglaxdirectsqlid PRIMARY KEY (axdirectsqlid)
)
>>

<<
ALTER TABLE axdirectsql ADD sqlquerycols VARCHAR2(4000) NULL
>>

<<
ALTER TABLE axdirectsql ADD cachedata VARCHAR2(1) NULL
>>

<<
ALTER TABLE axdirectsql ADD cacheinterval VARCHAR2(10) NULL
>>

<<
ALTER TABLE axdirectsql ADD encryptedflds VARCHAR2(4000) NULL
>>

<<
ALTER TABLE axdirectsql ADD adsdesc CLOB NULL
>>

<<
ALTER TABLE axdirectsql ADD smartlistcnd VARCHAR2(500) NULL
>>

<<
ALTER TABLE axdirectsql ADD pagination VARCHAR2(1) NULL
>>

<<
ALTER TABLE axdirectsql ADD applydimensions VARCHAR2(1) NULL
>>

<<
CREATE TABLE axdirectsql_metadata (
    axdirectsql_metadataid NUMBER(16) NOT NULL,
    axdirectsqlid NUMBER(16) NULL,
    axdirectsql_metadatarow NUMBER(10) NULL,
    fldname VARCHAR2(100) NULL,
    fldcaption VARCHAR2(100) NULL,
    normalized VARCHAR2(3) NULL,
    sourcetable VARCHAR2(50) NULL,
    sourcefld VARCHAR2(50) NULL,
    CONSTRAINT aglaxdirectsql_metadataid PRIMARY KEY (axdirectsql_metadataid)
)
>>

<<
ALTER TABLE axdirectsql_metadata ADD tbl_normalizedsource VARCHAR2(2000) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD tbl_hyperlink VARCHAR2(4000) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD hyp_struct VARCHAR2(500) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD hyp_structtype VARCHAR2(20) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD hyp_transid VARCHAR2(100) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD datatypeui VARCHAR2(20) NULL
>>

<<
ALTER TABLE axdirectsql_metadata ADD fdatatype VARCHAR2(2) NULL
>>

<<
UPDATE axdirectsql SET sqlname='axi_smartlist_ads_metadata', sqltext='select
    a1.sqlname,
    a1.sqltext,
    a1.sqlparams,
    a1.sqlquerycols,
    a1.encryptedflds,
    a1.cachedata,
    a1.cacheinterval,
    b.fldname,
    b.fldcaption,
    b."normalized" ,
    b.sourcetable ,
    b.sourcefld ,
    hl.hyp_structtype,
    hl.hyp_transid,
    hl.tbl_hyperlink,hl.hyp_inline,
    case
        when lower(a1.sqltext) like ''%--axp_filter%'' then ''T''
        else ''F''
    end as filters
from axdirectsql a1
join axpdef_smartlist a on a1.sqlname = a.adsname
join axpdef_smartlist_mdata b on a.axpdef_smartlistid =b.axpdef_smartlistid
left join(select axpdef_smartlistid,hfldname,hyp_structtype,hyp_transid, tbl_hyperlink,hyp_inline from axpdef_smartlist_hlink)hl
on hl.axpdef_smartlistid=a.axpdef_smartlistid and b.fldname = hl.hfldname
where a.adsname = :adsname
order by b.axpdef_smartlist_mdatarow ' WHERE sqlname='axi_smartlist_ads_metadata'
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990001,'F',0,null,'admin',to_date('17-02-26','DD-MM-RR'),'admin',to_date('17-02-26','DD-MM-RR'),null,1,1,null,null,null,'ds_smartlist_ads_metadata',null,'Metadata',1,TO_NCLOB(q'[select a.sqlname,b.fldname,b.fldcaption,b.fdatatype, b.normalized ,b.sourcetable ,b.sourcefld ,hyp_structtype,b.hyp_transid, b.tbl_hyperlink,

case when smartlistcnd like '%Dynamic select columns%' then 'T' else 'F' end dynamiccolumns,

case when smartlistcnd like '%Filter%' then coalesce(b.filter,'No') else 'F' end filters,

case when smartlistcnd like '%Pagination%' then 'T' else 'F' end pagination,

case when smartlistcnd like '%Sorting%' then 'T' else 'F' end sorting

from axdirectsql a left]')
|| TO_NCLOB(q'[ join axdirectsql_metadata b on a.axdirectsqlid =b.axdirectsqlid 

where sqlname = :adsname

order by b.axdirectsql_metadatarow ]'),'adsname','adsname~Character~','ALL',null,null,'T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990002,'F',0,null,'admin',to_date('17-02-26','DD-MM-RR'),'admin',to_date('17-02-26','DD-MM-RR'),null,1,1,null,null,null,'ds_smartlist_filters',null,'Metadata',1,'SELECT * from TABLE(fn_axpanalytics_filterdata( :ptransid, :psrctxt))','ptransid,psrctxt','ptransid~Character~,psrctxt~Character~','ALL',null,'column_value','T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990003,'F',0,null,'admin',to_date('17-02-26','DD-MM-RR'),'admin',to_date('17-02-26','DD-MM-RR'),null,1,1,null,null,null,'ds_getsmartlists',null,'Metadata',1,'select sqlname from axdirectsql a where sqlsrc=''Application''',null,null,'ALL',null,'sqlname','T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990004,'F',0,null,'admin',to_date('17-02-26','DD-MM-RR'),'admin',to_date('17-02-26','DD-MM-RR'),null,1,1,null,null,null,'Axi_metadata_struct_obj',null,'Metadata',1,'SELECT * from TABLE(fn_axi_struct_metadata( :pstructtype, :ptransid , :pobjtype ))','pstructtype,ptransid,pobjtype','pstructtype~Character~,ptransid~Character~,pobjtype~Character~','ALL',null,'objtype,objcaption,objname,dcname,asgrid','T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990005,'F',0,null,'admin',to_date('17-02-26','DD-MM-RR'),'admin',to_date('17-02-26','DD-MM-RR'),null,1,1,null,null,null,'Axi_getmetadata',null,'Metadata',1,'SELECT * FROM TABLE(fn_axi_metadata( :pstructtype , :pusername ))','pstructtype,pusername','pstructtype~Character~,pusername~Character~','ALL',null,'structtype,caption,transid','T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990006,'F',0,null,'admin',to_date('20-05-26','DD-MM-RR'),'admin',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_formnotifylist',null,'Metadata',1,'select form as displaydata, stransid name from axformnotify',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990007,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_pegnotifylist',null,'Metadata',1,'select name as displaydata from axnotificationdef',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990008,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_publishapi',null,'Metadata',1,'select publickey || '' '' || ''(''||apitype||'')'' as displaydata,publickey caption,publickey name from axpdef_publishapi  order by publickey asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990009,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_servernamelist',null,'Metadata',1,'select servername as displaydata from dwb_publishprops',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990010,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_usergrouplist',null,'Metadata',1,'select users_group_name as displaydata from axpdef_usergroups',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990011,'F',0,null,'admin',to_date('09-11-23','DD-MM-RR'),'admin',to_date('09-11-23','DD-MM-RR'),null,1,1,0,null,null,'Text_Field_Intelligence',null,'Metadata',1,TO_NCLOB(q'[select id,caption,source from(
select fname id,caption,'Form' source,2 ord from axpflds where asgrid='F' and tstruct = :txttransid 
union all
select db_varname,db_varcaption,'Axvars' ,3 ord from axpdef_axvars_dbvar a,axpdef_axvars b
where b.axpdef_axvarsid=a.axpdef_axvarsid 
union all
select 'username','Login username','App vars' ,4 ord from dual
union all
select 'usergroup','User role','App vars' ,4 ord from dual
union all
select fname,caption,'Glovar',5 ord from axpflds where tstruct='axglo'
o]')
|| TO_NCLOB(q'[rder by 4,1)a
]'),'txttransid','txttransid','ALL',null,null,'T','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990012,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_apinameslist',null,'Metadata',1,'select execapidefname as displaydata from executeapidef',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990013,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_cardlist',null,'Metadata',1,'select cardname as displaydata from axp_cards',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990014,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_customtype',null,'Metadata',1,'select typename || '' (''||datatype||'')'' as displaydata,typename as caption,typename as name from axp_customdatatype order by typename asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990015,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_dimensionlist',null,'Metadata',1,'select grpcaption ||'' ('' || grpname ||'')'' as displaydata, grpname as caption,grpname as name from axgroupingmst order by grpcaption asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990016,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_emaildef',null,'Metadata',1,'select emaildefname || '' (''||emailwhat||'')'' as displaydata,emaildefname as caption,emaildefname as name from emaildef order by emaildefname asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990017,'F',0,null,'admin',to_date('20-05-26','DD-MM-RR'),'admin',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_firesql',null,'Metadata',1,'SELECT * FROM TABLE(ISTF1415.axi_firesql_v2( :param1, :param2, :param3, :param4))','param1,param2,param3,param4','param1~~,param2~~,param3~~,param4~~','ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990018,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_inbound',null,'Metadata',1,'select axqueuename as displaydata,axqueuename as caption from AxInQueues order by axqueuename asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990019,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_jobs',null,'Metadata',1,'select jname || '' ('' || jobid ||'')'' as displaydata, jobid as caption,jobid as name from axpdef_jobs order by jname asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990020,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_outbound',null,'Metadata',1,'select axqueuename as displaydata, axqueuename as caption from AxOutQueuesmst order by axqueuename asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990021,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_adsfilteroperators',null,'Metadata',1,'SELECT ''='' AS displaydata, ''='' AS name UNION ALL SELECT ''<'',''<'' UNION ALL SELECT ''>'',''>'' UNION ALL SELECT ''<='',''<='' UNION ALL SELECT ''>='',''>='' UNION ALL SELECT ''between'',''between''',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990022,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_language',null,'Metadata',1,'select language as displaydata, language as caption from axpdef_language order by language asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
INSERT INTO axdirectsql
(
    axdirectsqlid,
    cancel,
    sourceid,
    mapname,
    username,
    modifiedon,
    createdby,
    createdon,
    wkid,
    app_level,
    app_desc,
    app_slevel,
    cancelremarks,
    wfroles,
    sqlname,
    ddldatatype,
    sqlsrc,
    sqlsrccnd,
    sqltext,
    paramcal,
    sqlparams,
    accessstring,
    groupname,
    sqlquerycols,
    cachedata,
    cacheinterval,
    encryptedflds,
    adsdesc,
    smartlistcnd
)
VALUES
(
    99999999990023,
    'F',
    0,
    NULL,
    'rekhancia',
    TO_TIMESTAMP('2025-12-23 13:35:16', 'YYYY-MM-DD HH24:MI:SS'),
    'rekhancia',
    TO_TIMESTAMP('2025-12-22 16:01:14', 'YYYY-MM-DD HH24:MI:SS'),
    NULL,
    1,
    1,
    NULL,
    NULL,
    NULL,
    'axi_nongridfieldlist',
    NULL,
    'Metadata',
    5,
    'SELECT
        caption || '' ('' || fname || '')'' displaydata,
        caption,
        fname name,
        tstruct,
        SUBSTR(modeofentry, 1, 1) moe,
        datatype,
        fldsql,
        dcname,
        asgrid,
        listvalues fromlist,
        srckey normalized,
        modeofentry
     FROM axpflds
     WHERE tstruct = :param1
       AND asgrid = ''F''
       AND hidden = ''F''
       AND readonly = ''F''
       AND modeofentry IN (''accept'', ''select'')
       AND savevalue = ''T''
       AND datatype NOT IN (''i'', ''t'')
       AND LOWER(fname) NOT LIKE ''axpfile%''
       AND LOWER(fname) NOT LIKE ''dc__image%''
     ORDER BY ordno',
    'param1',
    'param1',
    'ALL',
    NULL,
    NULL,
    'F',
    '6 Hr',
    NULL,
    NULL,
    NULL
)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990024,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_peglist',null,'Metadata',1,'select caption as displaydata from axpdef_peg_processmaster',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

-- old code (issue #196): AND (modeofentry = 'autogenerate' OR ((LOWER(allowduplicate) = 'f' OR datatype = 'c') AND LOWER(hidden) = 'f'))
-- new code: a field that allows duplicates is never offered as a key field; the OR datatype = 'c' let every visible character field through
-- old code: AND (modeofentry = 'autogenerate' OR (LOWER(allowduplicate) = 'f' AND LOWER(hidden) = 'f'))
-- new code: only character fields (datatype 'c') can be picked as a key field, besides autogenerate ones
-- old code: block markers commented out so the installer cannot pick it up
-- <<
-- Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990025,'F',0,null,'admin',to_date('2026-11-16 21:51:49','YYYY-MM-DD HH24:MI:SS'),'admin',to_date('2025-12-22 16:01:14','YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_primaryfieldlist',null,'Internal',1,'SELECT caption||'' (''||fname||'')'' displaydata, caption, fname name FROM axpflds WHERE tstruct = :param1 and dcname = ''dc1'' AND (modeofentry = ''autogenerate'' OR (LOWER(allowduplicate) = ''f'' AND LOWER(hidden) = ''f'' AND LOWER(datatype) = ''c'')) order by ordno asc','param1','param1~Character~','ALL',null,'displaydata,caption,name','F','6 Hr',null,null,null,'T','F')
-- >>

-- new code: same query as the Postgres row: the field rows of fn_axi_getstructs_obj (10 params, as sent by the palette)
<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990060,'F',0,null,'admin',to_date('2026-11-16 21:51:49','YYYY-MM-DD HH24:MI:SS'),'admin',to_date('2025-12-22 16:01:14','YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_primaryfieldlist',null,'Internal',1,'select * from TABLE(fn_axi_getstructs_obj(:param1, :param2, :param3, :param4, :param5, :param6, :param7, :param8, :param9, :param10)) where isfield = ''t''','param1,param2,param3,param4,param5,param6,param7,param8,param9,param10','param1~~,param2~~,param3~~,param4~~,param5~~,param6~~,param7~~,param8~~,param9~~,param10~~','ALL',null,'displaydata,id,caption,isfield,transrecordid','F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990026,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_resposibilitylist',null,'Metadata',1,'select distinct rname displaydata, rname caption, rname name from axuseraccess order by rname',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990027,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_rolelist',null,'Metadata',1,'select groupname as displaydata from axusergroups',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990028,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_rulenameslist',null,'Metadata',1,'select rulename as displaydata from axpdef_ruleeng',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990029,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_schedulenotifylist',null,'Metadata',1,'select name as displaydata from axperiodnotify',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990030,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_setfieldlist',null,'Metadata',1,'select caption||'' (''||fname||'')'' displaydata, caption, fname name, tstruct,substring(modeofentry,1,1) moe, axpflds.datatype,fldsql sql 
from axpflds where tstruct = :param1 
and dcname = ''dc1'' and hidden = ''F'' and savevalue = ''T'' and modeofentry in (''accept'',''select'') and axpflds.datatype <> ''i'' order by ordno asc','param1','param1~Character~','ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990031,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_structlist',null,'Metadata',1,'select * from axi_fn_getstructlist(:param1,:param2,:param3)','param1,param2,param3','param1~Character~,param2~Character~,param3~Character~','ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990032,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_structmetalist',null,'Metadata',1,'SELECT * from TABLE(fn_axi_getstructures_meta(:param1,:param2,:param3,:param4,:param5))','param1,param2,param3,param4,param5','param1~Character~,param2~Character~,param3~Character~,param4~Character~,param5~Character~','ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990033,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_tabledesc',null,'Metadata',1,'select dname as displaydata,dname as caption from axp_tabledescriptor order by dname asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990034,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_useractivation',null,'Metadata',1,'select pusername as displaydata from axuseractivations order by pusername asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990035,'F',0,null,'admin',to_date('21-05-26','DD-MM-RR'),'admin',to_date('21-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_userlist',null,'Metadata',1,'select username as displaydata from axusers',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990036,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_actorlist',null,'Metadata',1,'select actorname as displaydata from axpdef_peg_actor',null,null,'ALL',null,null,'F','6 Hr',null,null,null,null,null)
>>


<<
INSERT INTO AXDIRECTSQL (
    AXDIRECTSQLID, CANCEL, SOURCEID, MAPNAME, USERNAME, MODIFIEDON, CREATEDBY, CREATEDON,
    WKID, APP_LEVEL, APP_DESC, APP_SLEVEL, CANCELREMARKS, WFROLES, SQLNAME, DDLDATATYPE,
    SQLSRC, SQLSRCCND, SQLTEXT, PARAMCAL, SQLPARAMS, ACCESSSTRING, GROUPNAME, SQLQUERYCOLS,
    CACHEDATA, CACHEINTERVAL, ENCRYPTEDFLDS, ADSDESC, SMARTLISTCND, PAGINATION, APPLYDIMENSIONS
) VALUES (
    99999999990037,
    'F',
    0,
    NULL,
    'rekhancia',
    TO_DATE('20-05-26','DD-MM-RR'),
    'rekhancia',
    TO_DATE('20-05-26','DD-MM-RR'),
    NULL,
    1,
    1,
    NULL,
    NULL,
    NULL,
    'axi_adscolumnlist',
    NULL,
    'Metadata',
    1,
    'select b.fldcaption || ''('' || b.fldname || '')'' displaydata,
        b.fldname name,
        b.fldcaption caption,
        b.normalized,
        b.fdatatype,
        f.tablename sourcetable,
        f.fname sourcefld,
        CASE
            WHEN lower(sqltext) LIKE ''%--axp_filter%''
            THEN ''T''
            ELSE ''F''
        END AS filters
   from axdirectsql a
   left join axpdef_smartlist c
          on a.sqlname = c.adsname
   left join axpdef_smartlist_mdata b
          on b.axpdef_smartlistid = c.axpdef_smartlistid
   left join axpflds f
          on b.srctransid = f.tstruct
         and b.srcfldname = f.fname
  where a.sqlname = :param1
    and b.hide = ''No''',
    'param1',
    'param1~Character~',
    'ALL',
    NULL,
    NULL,
    'F',
    '6 Hr',
    NULL,
    NULL,
    NULL,
    NULL,
    NULL
)
>>



<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990038,'F',0,null,'rekhancia',to_date('20-05-26','DD-MM-RR'),'rekhancia',to_date('20-05-26','DD-MM-RR'),null,1,1,null,null,null,'axi_newsandannounce',null,'Metadata',1,'select title as displaydata,title as caption,title as name from axpdef_news_events order by title asc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
INSERT INTO axdirectsql (axdirectsqlid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level, app_desc, app_slevel, cancelremarks, wfroles, sqlname, ddldatatype, sqlsrc, sqlsrccnd, sqltext, paramcal, sqlparams, accessstring, groupname, sqlquerycols, cachedata, cacheinterval, encryptedflds, adsdesc, smartlistcnd) VALUES(99999999990039, 'F', 0, NULL, 'admin', to_date('2025-12-23 13:22:07', 'YYYY-MM-DD HH24:MI:SS'), 'admin', to_date('2025-12-19 16:06:57', 'YYYY-MM-DD HH24:MI:SS'), NULL, 1, 1, NULL, NULL, NULL, 'axi_getstructsdata', NULL, 'Metadata', 5, 'select * from TABLE(fn_axi_getstructs_obj(:param1, :param2, :param3, :param4, :param5, :param6, :param7, :param8, :param9, :param10))', 'param1,param2,param3,param4,param5,param6,param7,param8,param9,param10', 'param1~~,param2~~,param3~~,param4~~,param5~~,param6~~,param7~~,param8~~,param9~~,param10~~', 'ALL', NULL, NULL, 'F', '6 Hr', NULL, NULL, NULL)
>>


<<
INSERT INTO axdirectsql (axdirectsqlid, cancel, sourceid, mapname, username, modifiedon, createdby, createdon, wkid, app_level,app_desc, app_slevel, cancelremarks, wfroles, sqlname, ddldatatype, sqlsrc, sqlsrccnd, sqltext, paramcal, sqlparams, accessstring, groupname, sqlquerycols, cachedata, cacheinterval, encryptedflds, adsdesc, smartlistcnd, pagination, applydimensions) values (99999999990051, 'F', 0, NULL, 'admin', TO_DATE('2025-12-23 13:22:07', 'YYYY-MM-DD HH24:MI:SS'), 'admin',
  TO_DATE('2025-12-19 16:06:57', 'YYYY-MM-DD HH24:MI:SS'), NULL, 1, 1, NULL, NULL, NULL, 'axi_smartviewlist', NULL, 'Metadata', 1,
  'select adsname as displaydata,adsname as caption,adsname as name from axpdef_smartlist order by adsname asc', NULL, NULL, 'ALL',
  NULL, NULL, 'F', '6 Hr', NULL, NULL, NULL, NULL, NULL)
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990052,'F',0,null,'admin',TO_DATE('2025-12-23 13:22:07', 'YYYY-MM-DD HH24:MI:SS'),'admin',TO_DATE('2025-12-19 16:06:57', 'YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_userpwd',null,'Metadata',1,'select password  from axusers where username = :param1','param1','param1~Character~','ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>

<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990053,'F',0,null,'admin',TO_DATE('2026-10-29 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),'admin',TO_DATE('2026-10-29 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_userlicactivation',null,'Metadata',1,'select username, to_char(licactivation) as licactivation from axusers where username = :param1','param1','param1~Character~','ALL',null,null,'F','6 Hr',null,null,null,'T','F')
>>


<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990061,'F',0,null,'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_installed_products',null,'Metadata',1,'select distinct product_name, product_version, case when lower(product_type) in (''product'',''productversion'') then ''productversion'' else lower(product_type) end as product_type from axi_installed_products where installation_status = ''Installed''',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'F','F')
>>
<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990062,'F',0,null,'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_installed_products_log',null,'Metadata',1,'select product_name, product_version, case when lower(product_type) in (''product'',''productversion'') then ''productversion'' else lower(product_type) end as product_type, repository_name, branch_name, installed_by, to_char(installed_on, ''YYYY-MM-DD HH24:MI:SS'') as installed_on, installation_status, installation_remarks from axi_installed_products where product_type is not null order by installed_on desc',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'F','F')
>>
<<
Insert into AXDIRECTSQL (AXDIRECTSQLID,CANCEL,SOURCEID,MAPNAME,USERNAME,MODIFIEDON,CREATEDBY,CREATEDON,WKID,APP_LEVEL,APP_DESC,APP_SLEVEL,CANCELREMARKS,WFROLES,SQLNAME,DDLDATATYPE,SQLSRC,SQLSRCCND,SQLTEXT,PARAMCAL,SQLPARAMS,ACCESSSTRING,GROUPNAME,SQLQUERYCOLS,CACHEDATA,CACHEINTERVAL,ENCRYPTEDFLDS,ADSDESC,SMARTLISTCND,PAGINATION,APPLYDIMENSIONS) values (99999999990063,'F',0,null,'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),'admin',TO_DATE('2026-12-07 12:00:00', 'YYYY-MM-DD HH24:MI:SS'),null,1,1,null,null,null,'axi_existing_structures',null,'Metadata',1,'select ''tstruct'' as objtype, lower(name) as name from tstructs union all select ''iview'' as objtype, lower(name) as name from iviews',null,null,'ALL',null,null,'F','6 Hr',null,null,null,'F','F')
>>
