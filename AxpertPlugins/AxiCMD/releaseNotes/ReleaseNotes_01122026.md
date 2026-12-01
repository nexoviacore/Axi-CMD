# AxiCMD – Release Notes (01 Dec 2026)

---

## Enhancements: 

### 1. Edit and View commands: find a record by key field or by other fields

The Edit and View commands work the same way.

**1. Tstruct with a key field**

- `<tstruct> Edit` / `<tstruct> View` lists the key field values first.
- A read-only **Keyfield (fieldname)** label is shown next to a clickable **Search with other fields** button.
- **Search with other fields** shows the tstruct's other fields. The key field itself is not in this list.
- In the field list, the **Keyfield (fieldname)** button is clickable and goes back to the key field values.
- After a field is picked, a read-only **Selected Field: \<caption\>(\<fieldname\>)** label is shown next to **Search with other fields**, and the field's values are listed. Clicking **Search with other fields** returns to the field list.
- If the key field is the only searchable field, the message "No other searchable fields" is shown, and the **Keyfield** button still works.

**2. Tstruct without a keyfield**

- The field list is shown directly, with no Keyfield button.
- Only fields that are Autogenerate, or that have Allow Duplicate set to false, are listed.
- After a field is picked, the **Selected Field** label and **Search with other fields** are shown, as above.

**3. Tstruct with no key field and no non-duplicate fields**

- **Scenario:** The tstruct has no key field configured, no field set to Autogenerate, and every field has Allow Duplicate set to true. No field can identify a single record, so the field list is empty.
- **Message:** `<tstruct> Edit` / `<tstruct> View` shows this message in place of the field list:

  `Keyfield is not Defined/Available to Edit the data for "<tstruct>"`

- **Configure Keyfield** on the same tstruct shows the same message.

### 2. Configurable Git account and repository (via TStruct)

- A TStruct form where users configure the Git account and repository.
- Fields: Git account/username, repository and access token.

### 3. Install command: `queuejson` removed from the payload

---

## Bug Fixes

### 4. Clear Cache and Reload in pop-up mode replaces the normal-mode form

- **Issue:** Open any form in normal mode, then use the View action to open a different form's create page in pop-up mode. Clicking **Clear Cache and Reload** in the pop-up changed the normal-mode form to the pop-up's form, and the pop-up kept loading.

### 5. Tstruct and Iview with the same transid/caption

- **Issue:** When a Tstruct and an Iview have the same transid or caption, selecting the Iview showed the View, Create, Edit and Source options.
- **Example:** "Duplicate Name Tstruct vs Iview" in pgbase114.

### 6. Run command: Submit and New buttons not listed

- **Issue:** The Submit and New buttons were not listed in the Run command.
