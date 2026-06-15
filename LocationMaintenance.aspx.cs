using DevExpress.Utils;
using DevExpress.Web;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Web.UI;
using System.Data;
using DevExpress.Web;

namespace BIIS_PORTAL.tvs_loc_maintenance
{
    public partial class LocationMaintenance : System.Web.UI.Page
    {

        // PAGE LOAD
// Restores grid data from Session during postbacks,
// sorting, filtering, and paging.
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsersTable"] != null)
                {
                    gvLocations.DataSource = Session["UsersTable"];
                    gvLocations.DataBind();
                }

                if (Session["OverrideAccountsTable"] != null)
                {
                    gvUsers.DataSource = Session["OverrideAccountsTable"];
                    gvUsers.DataBind();
                }
            }
        }

        // GRID CALLBACK SUPPORT
        // Rebinds Override Accounts grid from Session when
        // DevExpress sorting/filtering/paging.
        protected void gvUsers_DataBinding(object sender, EventArgs e)
        {
            gvUsers.DataSource = Session["OverrideAccountsTable"];
        }


        // GRID CALLBACK SUPPORT
        // Rebinds User Master grid from Session when
        // DevExpress performs sorting/filtering/paging.
        protected void gvLocations_DataBinding(object sender, EventArgs e)
        {
            gvLocations.DataSource = Session["UsersTable"];
        }


        // LOCATION SEARCH
        // Triggered when user selects a location and clicks
        // Search. Retrieves the location IP and loads:
        //
        // USER MASTER TAB  -> USER_MSTR
        // ADD USERS TAB    -> TVS_OVERRIDE_ACCOUNTS
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvLocations.DataSource = null;
            gvLocations.DataBind();

            gvUsers.DataSource = null;
            gvUsers.DataBind();

            if (cmbLocationType.Value == null || string.IsNullOrWhiteSpace(cmbLocationType.Value.ToString()))
            {
                return;
            }

            string selectedLocation = cmbLocationType.Value.ToString();

            LocationConnectionInfo connInfo =
                GetLocationConnection(selectedLocation);

            if (connInfo == null ||
                string.IsNullOrWhiteSpace(connInfo.IpAddress))
            {
                return;
            }

            string ipAddress = connInfo.IpAddress;

            Session["SelectedLocationIP"] = connInfo.IpAddress;
            Session["SelectedLocationUser"] = connInfo.Username;
            Session["SelectedLocationPass"] = connInfo.Password;

            LoadUsers(ipAddress);              // USER_MSTR for gvLocations
            LoadOverrideAccounts(ipAddress);   // TVS_OVERRIDE_ACCOUNTS for gvUsers
        }

        // LOCATION LOOKUP
        // Retrieves the Oracle connection string/IP address
        // for the selected location from LOCATION_MSTR.
        private string GetLocationIP(string locationName)
        {

            string connStr = ConfigurationManager
                .ConnectionStrings["BIVAIS_CONSO_OracleDataAccessClient"]
                .ConnectionString;

            string sql = @"
           SELECT IP_ADDRESS
            FROM LOCATION_MSTR
            WHERE LOCATION_NAME = :loc
              AND IP_ADDRESS IS NOT NULL
              AND USERNAME IS NOT NULL
              AND PASSWORD IS NOT NULL
              AND SERVER_TYPE = 'PRIMARY'";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {

                cmd.Parameters.Add("loc", OracleDbType.Varchar2).Value = locationName;

                conn.Open();


                object result = cmd.ExecuteScalar();


                return result == null ? "" : result.ToString();
            }
        }

        // USER MASTER LOADER
        // Connects to the selected location database and
        // loads USER_MSTR records.
        //
        // Excludes password-deactivated users.
        // Supports search by USER ID or FULLNAME.
        // Prioritizes users with FSC/ARR overrides.
        private void LoadUsers(string ipAddress, string userIdFilter = "")
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
            SELECT USER_ID, FULLNAME, GROUP_ID, SECTION_CODE, TVS_ARR_OVERRIDE, TVS_FSC_OVERRIDE
            FROM USER_MSTR
            WHERE UPPER(NVL(PASSWORD, '')) <> 'DEACTIVATED'
              AND (
                   :userIdFilter IS NULL
                   OR TRIM(:userIdFilter) = ''
                   OR UPPER(USER_ID) LIKE '%' || UPPER(:userIdFilter) || '%'
                   OR UPPER(FULLNAME) LIKE '%' || UPPER(:userIdFilter) || '%'
              )
                    ORDER BY CASE WHEN TVS_FSC_OVERRIDE = 1 OR TVS_ARR_OVERRIDE = 1 THEN 1 ELSE 0 END DESC, FULLNAME";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            using (OracleDataAdapter da = new OracleDataAdapter(cmd))
            {
                cmd.Parameters.Add("userIdFilter", OracleDbType.Varchar2).Value =
                    string.IsNullOrWhiteSpace(userIdFilter) ? "" : userIdFilter.Trim();

                DataTable dt = new DataTable();
                da.Fill(dt);

                Session["UsersTable"] = dt;

                gvLocations.DataSource = dt;
                gvLocations.DataBind();
            }

        }


        // OVERRIDE ACCOUNT LOADER
        // Connects to the selected location database and
        // loads TVS_OVERRIDE_ACCOUNTS records.
        //
        // Supports search by USER ID or FULLNAME.
        // Prioritizes ACTIVE users.
        private void LoadOverrideAccounts(string ipAddress, string userIdFilter = "")
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
                SELECT
                    T.USER_ID,
                    U.FULLNAME,
                    U.GROUP_ID,
                    U.SECTION_CODE,
                    T.LOCATION_CODE,
                    T.ACTIVE,
                    T.DATE_CREATED
                FROM BIVIMSDB.TVS_OVERRIDE_ACCOUNTS T
                LEFT JOIN USER_MSTR U
                    ON U.USER_ID = T.USER_ID
            WHERE (
                   :userIdFilter IS NULL
                   OR TRIM(:userIdFilter) = ''
                   OR UPPER(T.USER_ID) LIKE '%' || UPPER(:userIdFilter) || '%'
                   OR UPPER(U.FULLNAME) LIKE '%' || UPPER(:userIdFilter) || '%'
            )
                ORDER BY T.ACTIVE DESC, T.DATE_CREATED DESC";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            using (OracleDataAdapter da = new OracleDataAdapter(cmd))
            {
                cmd.Parameters.Add("userIdFilter", OracleDbType.Varchar2).Value =
                    string.IsNullOrWhiteSpace(userIdFilter) ? "" : userIdFilter.Trim();

                DataTable dt = new DataTable();
                da.Fill(dt);

                Session["OverrideAccountsTable"] = dt;

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        // USER MASTER SEARCH
        // Searches USER_MSTR by USER ID or FULLNAME.
        protected void btnSearchOverrideUser_Click(object sender, EventArgs e)
        {
            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "selectLocation",
                    "Swal.fire('Warning', 'Please select a location first.', 'warning');",
                    true);

                pcTabs.ActiveTabIndex = 0;
                return;
            }

            LoadUsers(ipAddress, txtSearchOverrideUserId.Text.Trim());



            if (gvLocations.VisibleRowCount == 0 &&
    !string.IsNullOrWhiteSpace(txtSearchOverrideUserId.Text))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "noResults",
                    "Swal.fire('No Results', 'User not found or user password is deactivated.', 'warning');",
                    true);
            }
            pcTabs.ActiveTabIndex = 0;
        }


        // USER MASTER CLEAR SEARCH
        // Clears search textbox and reloads all USER_MSTR
        // records for the selected location.
        protected void btnClearOverrideUserSearch_Click(object sender, EventArgs e)
        {
            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            txtSearchOverrideUserId.Text = "";

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                lblPopupMessage.Text = "Please select a location first.";
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 0;
                return;
            }

            LoadUsers(ipAddress);
            pcTabs.ActiveTabIndex = 0;
        }

        // OVERRIDE ACCOUNT SEARCH
        // Searches TVS_OVERRIDE_ACCOUNTS by USER ID
        // or FULLNAME.
        protected void btnSearchUser_Click(object sender, EventArgs e)
        {
            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                lblPopupMessage.Text = "Please select a location first.";
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
                return;
            }

            LoadOverrideAccounts(ipAddress, txtSearchUserId.Text.Trim());

            if (gvUsers.VisibleRowCount == 0 &&
    !string.IsNullOrWhiteSpace(txtSearchUserId.Text))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "noResults",
                    "Swal.fire('No Results', 'User not found or user password is deactivated.', 'warning');",
                    true);
            }

            pcTabs.ActiveTabIndex = 1;
        }


        // OVERRIDE ACCOUNT CLEAR SEARCH
        // Clears search textbox and reloads all override
        // accounts for the selected location.
        protected void btnClearUserSearch_Click(object sender, EventArgs e)
        {
            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            txtSearchUserId.Text = "";

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                lblPopupMessage.Text = "Please select a location first.";
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
                return;
            }

            LoadOverrideAccounts(ipAddress);
            pcTabs.ActiveTabIndex = 1;
        }

        // GRID PAGING SUPPORT
        // Rebinds User Master grid when changing pages.
        protected void gvLocations_PageIndexChanged(object sender, EventArgs e)
        {
            if (Session["UsersTable"] != null)
            {
                gvLocations.DataSource = Session["UsersTable"];
                gvLocations.DataBind();

            }
        }

        // GRID PAGING SUPPORT
        // Rebinds Override Accounts grid when changing pages.
        protected void gvUsers_PageIndexChanged(object sender, EventArgs e)
        {
            if (Session["OverrideAccountsTable"] != null)
            {
                gvUsers.DataSource = Session["OverrideAccountsTable"];
                gvUsers.DataBind();
            }
        }



        // FSC / ARR OVERRIDE UPDATE
        // Updates a single override flag in USER_MSTR.
        //
        // TVS_FSC_OVERRIDE
        // TVS_ARR_OVERRIDE
        private void UpdateSingleOverride(string userId, string columnName, int value)
        {
            string ipAddress =
                Convert.ToString(Session["SelectedLocationIP"]);

            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = $@"
        UPDATE USER_MSTR
        SET {columnName} = :value
        WHERE USER_ID = :userId";

            using (OracleConnection conn =
                new OracleConnection(connStr))
            using (OracleCommand cmd =
                new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("value", OracleDbType.Int32).Value = value;
                cmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ADD USER TO OVERRIDE ACCOUNTS
        // Inserts a selected user into
        // TVS_OVERRIDE_ACCOUNTS and creates audit logs.
        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            string userId = cmbUserSelect.Value == null ? "" : cmbUserSelect.Value.ToString();
            string locationName = cmbLocationType.Value == null ? "" : cmbLocationType.Value.ToString();
            string ipAddress = Session["SelectedLocationIP"] == null ? "" : Session["SelectedLocationIP"].ToString();

            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(locationName) ||
                string.IsNullOrWhiteSpace(ipAddress))
            {
                lblPopupMessage.Text = "Failed: missing User ID or Location.";
                popupMessage.ShowOnPageLoad = true;
                popupAddUser.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
                return;
            }

            string locationCode = GetLocationCode(locationName);

            if (string.IsNullOrWhiteSpace(locationCode))
            {
                lblPopupMessage.Text = "Failed: location code not found.";
                popupMessage.ShowOnPageLoad = true;
                popupAddUser.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
                return;
            }

            try
            {
                if (OverrideAccountExists(userId, locationCode, ipAddress))
                {
                    lblPopupMessage.Text = "User already exists for this location.";
                    popupMessage.ShowOnPageLoad = true;
                    pcTabs.ActiveTabIndex = 1;
                    return;
                }

                // MAIN INSERT
                InsertOverrideAccount(userId, locationCode, ipAddress);

                // GRID RELOAD ALWAYS AFTER SUCCESSFUL INSERT
                LoadOverrideAccounts(ipAddress);
                gvUsers.DataSource = Session["OverrideAccountsTable"];
                gvUsers.DataBind();

                // LOGGING SHOULD NOT BREAK MAIN FLOW
                try
                {
                    InsertLocationMaintenanceLog(userId, locationCode, "ADDED USER");

                }
                catch (Exception logEx)
                {

                    lblPopupMessage.Text = "User added successfully, but log insert failed: " + logEx.Message;
                    popupMessage.ShowOnPageLoad = true;
                    popupAddUser.ShowOnPageLoad = false;
                    pcTabs.ActiveTabIndex = 1;
                    return;
                }

                popupAddUser.ShowOnPageLoad = false;
                lblPopupMessage.Text = "User has been added successfully.";
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
            }
            catch (Exception ex)
            {
                try
                {
                    InsertLocationMaintenanceLog(userId, locationCode, "FAILED ADD USER");
                }
                catch
                {
                }

                lblPopupMessage.Text = "Failed to add user: " + ex.Message;
                popupMessage.ShowOnPageLoad = true;
                popupAddUser.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;
            }
        }


        // LOCATION CODE LOOKUP
        // Retrieves LOCATION_CODE from LOCATION_MSTR
        private string GetLocationCode(string locationName)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["BIVAIS_CONSO_OracleDataAccessClient"]
                .ConnectionString;

            string sql = @"
            SELECT LOCATION_CODE 
            FROM VIMS_PAYMENT.LOCATION_MSTR
            WHERE LOCATION_NAME = :loc";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("loc", OracleDbType.Varchar2).Value = locationName;

                conn.Open();
                object result = cmd.ExecuteScalar();

                return result == null ? "" : result.ToString();
            }
        }

        // OVERRIDE ACCOUNT INSERT
        // Creates a new TVS_OVERRIDE_ACCOUNTS record
        // in the selected location database.
        private void InsertOverrideAccount(string userId, string locationCode, string ipAddress)
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
            INSERT INTO BIVIMSDB.TVS_OVERRIDE_ACCOUNTS (USER_ID, LOCATION_CODE, ACTIVE)
            VALUES (:userId, :locationCode, 1)";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
                cmd.Parameters.Add("locationCode", OracleDbType.Varchar2).Value = locationCode;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // OPEN ADD USER POPUP
        // Loads available USER_MSTR users into the
        // popup combobox.

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                lblPopupMessage.Text = "Please select a location first.";
                popupMessage.ShowOnPageLoad = true;
                return;
            }

            LoadPopupUsers(ipAddress);
            popupAddUser.ShowOnPageLoad = true;
        }


        // DUPLICATE CHECK
        // Verifies whether the user already exists in
        // TVS_OVERRIDE_ACCOUNTS.
        private bool OverrideAccountExists(string userId, string locationCode, string ipAddress)
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
            SELECT COUNT(*)
            FROM BIVIMSDB.TVS_OVERRIDE_ACCOUNTS
            WHERE USER_ID = :userId
              AND LOCATION_CODE = :locationCode";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
                cmd.Parameters.Add("locationCode", OracleDbType.Varchar2).Value = locationCode;

                conn.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }
        // POPUP USER LOADER
        // Loads active USER_MSTR users into the Add User
        // popup dropdown.
        //
        // Excludes PASSWORD='DEACTIVATED' users.
        private void LoadPopupUsers(string ipAddress)
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
            SELECT
                USER_ID,
                FULLNAME,
                SECTION_CODE,
                GROUP_ID
            FROM USER_MSTR
            WHERE UPPER(NVL(PASSWORD, '')) <> 'DEACTIVATED'
            ORDER BY FULLNAME";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            using (OracleDataAdapter da = new OracleDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUserSelect.DataSource = dt;
                cmbUserSelect.ValueField = "USER_ID";
                cmbUserSelect.TextField = "FULLNAME";
                cmbUserSelect.DataBind();
            }
        }

        // AUDIT LOGGING
        // Records all maintenance actions:
        //
        // ADDED USER
        // ACTIVATED USER
        // DEACTIVATED USER
        // SET FSC OVERRIDE
        // SET ARR OVERRIDE
        // REMOVED FSC OVERRIDE
        // REMOVED ARR OVERRIDE
        private void InsertLocationMaintenanceLog(string userId, string locationCode, string actionType)
        {
            string connStr = ConfigurationManager.ConnectionStrings["BI_ESERVICES_OracleDataAccessClient"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand())
            {
                cmd.Connection = conn;

                string createdBy = Session["Username"] == null
                    ? "SYSTEM"
                    : Session["Username"].ToString();

                cmd.CommandText = @"
                INSERT INTO BI_VAIS_2.LOCATION_MAINTENANCE_LOGS
                (USER_ID, LOCATION_CODE, CREATED_BY, DATE_CREATED, ACTION_TYPE)
                VALUES
                (:userId, :locationCode, :createdBy, SYSDATE, :actionType)";

                cmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
                cmd.Parameters.Add("locationCode", OracleDbType.Varchar2).Value = locationCode;
                cmd.Parameters.Add("createdBy", OracleDbType.Varchar2).Value = createdBy;
                cmd.Parameters.Add("actionType", OracleDbType.NVarchar2).Value = actionType;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        // ACTIVE TOGGLE INITIALIZATION
        // Assigns unique client-side IDs to Active toggles.
        protected void ActiveToggleCheckBox_Init(object sender, EventArgs e)
        {
            ASPxCheckBox chk = sender as ASPxCheckBox;
            if (chk == null) return;

            GridViewDataItemTemplateContainer container = chk.NamingContainer as GridViewDataItemTemplateContainer;
            if (container == null) return;

            chk.ClientInstanceName = "activeChk_" + container.KeyValue.ToString().Replace(";", "_");
        }
        // ACTIVE TOGGLE HANDLER
        // Activates/Deactivates override accounts and
        // creates audit logs.
        protected void ActiveToggleCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ASPxCheckBox chk = sender as ASPxCheckBox;
            if (chk == null) return;

            GridViewDataItemTemplateContainer container = chk.NamingContainer as GridViewDataItemTemplateContainer;
            if (container == null) return;

            string userId = Convert.ToString(DataBinder.Eval(container.DataItem, "USER_ID"));
            string locationCode = Convert.ToString(DataBinder.Eval(container.DataItem, "LOCATION_CODE"));

            int active = chk.Checked ? 1 : 0;

            string ipAddress = Session["SelectedLocationIP"] == null
                ? ""
                : Session["SelectedLocationIP"].ToString();

            if (string.IsNullOrWhiteSpace(ipAddress))
                return;

            try
            {

                UpdateOverrideAccountActive(userId, locationCode, active, ipAddress);


                LoadOverrideAccounts(ipAddress);


                string message = active == 1 ? "User activated successfully." : "User deactivated successfully.";
                lblPopupMessage.Text = message;
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;


                try
                {
                    InsertLocationMaintenanceLog(
                        userId,
                        locationCode,
                        active == 1 ? "ACTIVATED USER" : "DEACTIVATED USER"
                    );
                }
                catch
                {
                    // logging should never break main flow
                }
            }
            catch (Exception ex)
            {
                lblPopupMessage.Text = "Failed to update active status: " + ex.Message;
                popupMessage.ShowOnPageLoad = true;
                pcTabs.ActiveTabIndex = 1;

                //  log failure too
                try
                {
                    InsertLocationMaintenanceLog(userId, locationCode, "FAILED TO UPDATE ACTIVE");
                }
                catch
                {
                }
            }
        }
        // FSC OVERRIDE HANDLER
        // Updates TVS_FSC_OVERRIDE and creates audit logs.
        protected void chkFSC_CheckedChanged(object sender, EventArgs e)
        {
            ASPxCheckBox chk = sender as ASPxCheckBox;

            GridViewDataItemTemplateContainer container =
                chk.NamingContainer as GridViewDataItemTemplateContainer;

            string userId = container.KeyValue.ToString();

            int fscValue = chk.Checked ? 1 : 0;

            UpdateSingleOverride(userId, "TVS_FSC_OVERRIDE", fscValue);

            try
            {
                string locationCode = GetLocationCode(
                    Convert.ToString(Session["SelectedLocationName"])
                );

                InsertLocationMaintenanceLog(
                    userId,
                    locationCode,
                    fscValue == 1
                        ? "SET FSC OVERRIDE"
                        : "REMOVED FSC OVERRIDE");
            }
            catch
            {
            }

            string ipAddress = Convert.ToString(Session["SelectedLocationIP"]);

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                LoadUsers(ipAddress, txtSearchOverrideUserId.Text.Trim());
            }
        }
        // ARR OVERRIDE HANDLER
        // Updates TVS_ARR_OVERRIDE and creates audit logs.
        protected void chkARR_CheckedChanged(object sender, EventArgs e)
        {
            ASPxCheckBox chk = sender as ASPxCheckBox;

            GridViewDataItemTemplateContainer container =
                chk.NamingContainer as GridViewDataItemTemplateContainer;

            string userId = container.KeyValue.ToString();

            int arrValue = chk.Checked ? 1 : 0;

            UpdateSingleOverride(userId, "TVS_ARR_OVERRIDE", arrValue);

            try
            {
                string locationCode = GetLocationCode(
                    Convert.ToString(Session["SelectedLocationName"])
                );

                InsertLocationMaintenanceLog(
                    userId,
                    locationCode,
                    arrValue == 1
                        ? "SET ARR OVERRIDE"
                        : "REMOVED ARR OVERRIDE");
            }
            catch
            {
            }

            string ipAddress = Convert.ToString(Session["SelectedLocationIP"]);

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                LoadUsers(ipAddress, txtSearchOverrideUserId.Text.Trim());
            }
        }
        // ACTIVE STATUS UPDATE
        // Updates ACTIVE flag in TVS_OVERRIDE_ACCOUNTS.
        private void UpdateOverrideAccountActive(string userId, string locationCode, int active, string ipAddress)
        {
            string username =
                Convert.ToString(Session["SelectedLocationUser"]);

            string password =
                Convert.ToString(Session["SelectedLocationPass"]);

            string connStr =
                $"DATA SOURCE={ipAddress};" +
                $"USER ID={username};" +
                $"PASSWORD={password}";

            string sql = @"
        UPDATE BIVIMSDB.TVS_OVERRIDE_ACCOUNTS
        SET ACTIVE = :active
        WHERE USER_ID = :userId
          AND LOCATION_CODE = :locationCode";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("active", OracleDbType.Int32).Value = active;
                cmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
                cmd.Parameters.Add("locationCode", OracleDbType.Varchar2).Value = locationCode;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        private LocationConnectionInfo GetLocationConnection(string locationName)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["BIVAIS_CONSO_OracleDataAccessClient"]
                .ConnectionString;

            string sql = @"
        SELECT IP_ADDRESS,
               USERNAME,
               PASSWORD
        FROM LOCATION_MSTR
        WHERE LOCATION_NAME = :loc
          AND SERVER_TYPE = 'PRIMARY'";

            using (OracleConnection conn = new OracleConnection(connStr))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("loc", OracleDbType.Varchar2).Value = locationName;

                conn.Open();

                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new LocationConnectionInfo
                        {
                            IpAddress = dr["IP_ADDRESS"].ToString(),
                            Username = dr["USERNAME"].ToString(),
                            Password = dr["PASSWORD"].ToString()
                        };
                    }
                }
            }

            return null;
        }
        public class LocationConnectionInfo
        {
            public string IpAddress { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }
    }

}