### 1. Configurable Git Account and Repository (via TStruct)
- Provide a TStruct form where users can configure the Git account and the Git repository.
- Fields: Git account/username, repository  and access token.



### 2. Enhance the Edit and View Commands
- Add a search option to the Edit and View commands.
- Add a **Search with fields** button next to the search fields; clicking it filters the results.
- Allow searching by the relevant fields (for example, name, type, status).
.

### 3. No Duplicate Values in Fields

### 4. Remove the queuejson from the install command payload. 

5. Open any form in normal mode and open different form create page in pop up mode using View action.Click on Clear Cache and Reload form option in pop up mode.Observed that the form in normal mode is changed to the form opened in pop up mode.And it keeps on loading in pop up.

6. When Tstruct and Iview have same transid/caption,then selecting iview is displaying View,Create,Edit,Source options.
Tstruct/iview name: Duplicate Name Tstruct vs Iview in pgbase114

7. In Run Command Submit and New buttons were not listing. 

Edit and view command changes: 
1. If the keyfield is configured for a tstruct. Show button "search with field". (The hint should be a tooltip). Implement a button called Keyfield (field name) (unclickable) values.  clickable button "Search with other fields". If a user click on field we need to bring the field values. 
2. If the keyfield is not defined do not show keyfield button. show the field name directly. 
3. If the keyfield and fields have allowduplicate true means we need to throw a toast message. No keyfield and allowduplicate false is not configured.  
