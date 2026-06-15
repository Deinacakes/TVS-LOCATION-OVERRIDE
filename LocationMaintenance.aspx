<%@ Page Title="" Language="C#" MasterPageFile="~/MasterRoot.Master" AutoEventWireup="true" CodeBehind="LocationMaintenance.aspx.cs" Inherits="BIIS_PORTAL.tvs_loc_maintenance.LocationMaintenance" %>


<asp:Content ID="Content1" ContentPlaceHolderID="contentplaceholder_MasterRoot_Head" runat="server">
      <link href="../tvs_loc_maintenance/css/style.css" rel="stylesheet" />

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        function updateCheckBoxState(s, e) {
            var el = s.GetMainElement();
            if (!el) return;

            el.classList.remove("toggle-on", "toggle-off", "toggle-neutral");

            var state = s.GetCheckState();

            if (state === "Checked")
                el.classList.add("toggle-on");
            else if (state === "Unchecked")
                el.classList.add("toggle-off");
            else
                el.classList.add("toggle-neutral");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="contentplaceholder_MasterRoot_Content" runat="server">
    <!-- TOP HEADER -->
    <div class="visa-topbar">
        <div class="visa-topbar-left">
            <div class="system-logo">
                <img src="/tvs/images/BI-LOGO.png" alt="System Logo" />
            </div>

            <div class="system-title-wrapper">
                <div class="system-title">TVS OVERRIDE MAINTENANCE SYSTEM</div>
                <div class="system-subtitle">TVS OVERRIDE MAINTENANCE SYSTEM </div>
            </div>
        </div>
    </div>
    <div class="header-container">
    </div>

    <div class="search-panel">
        <div class="search-table">

            <div class="search-item">
                <dx:ASPxLabel
                    ID="lblLocation"
                    runat="server"
                    Text="Select Location"
                    CssClass="search-label" />

                <dx:ASPxComboBox
                    ID="cmbLocationType"
                    runat="server"
                    Width="200px"
                    DataSourceID="cmbLocationTypeDS"
                    ValueField="LOCATION_NAME"
                    TextField="LOCATION_NAME"
                    ValueType="System.String">
                </dx:ASPxComboBox>
            </div>

            <div class="search-item" style="justify-content: flex-end;">
                <dx:ASPxButton
                    ID="btnSearch"
                    runat="server"
                    Text="Search"
                    OnClick="btnSearch_Click"
                    AutoPostBack="True"
                    CssClass="scan-search-btn" />
            </div>

        </div>
    </div>
    <dx:ASPxPageControl
        ID="pcTabs"
        runat="server"
        Width="100%"
        ActiveTabIndex="0"
        EnableCallBacks="False">


        <TabPages>



            <dx:TabPage Text="USER MASTER" Name="USER MASTER">
                <ContentCollection>
                    <dx:ContentControl runat="server">

                        <div class="scan-card">

                            <div class="card-header">
                                <span class="card-title">USER MASTER USERS</span>

                                <div style="display: flex; gap: 10px; align-items: center;">
                                    <dx:ASPxTextBox
                                        ID="txtSearchOverrideUserId"
                                        runat="server"
                                        Width="180px"
                                        NullText="Search User ID or Full Name">
                                    </dx:ASPxTextBox>

                                    <dx:ASPxButton
                                        ID="btnSearchOverrideUser"
                                        runat="server"
                                        Text="Search"
                                        AutoPostBack="True"
                                        CssClass="scan-search-btn"
                                        OnClick="btnSearchOverrideUser_Click" />

                                    <dx:ASPxButton
                                        ID="btnClearOverrideUserSearch"
                                        runat="server"
                                        Text="Clear"
                                        AutoPostBack="True"
                                        CssClass="scan-search-btn"
                                        OnClick="btnClearOverrideUserSearch_Click" />
                                </div>
                            </div>

                            <dx:ASPxGridView
                                ID="gvLocations"
                                runat="server"
                                Width="100%"
                                AutoGenerateColumns="False"
                                KeyFieldName="USER_ID"
                                OnPageIndexChanged="gvLocations_PageIndexChanged"
                                OnDataBinding="gvLocations_DataBinding">

                                <Columns>
                                    <dx:GridViewDataTextColumn
                                        FieldName="USER_ID"
                                        Caption="USER ID"
                                        VisibleIndex="0">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="FULLNAME"
                                        Caption="FULL NAME"
                                        VisibleIndex="1">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="GROUP_ID"
                                        Caption="GROUP ID"
                                        VisibleIndex="2">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="SECTION_CODE"
                                        Caption="SECTION CODE"
                                        VisibleIndex="3">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
    Caption="FSC OVERRIDE"
    VisibleIndex="4">

    <CellStyle HorizontalAlign="Center" />
    <HeaderStyle HorizontalAlign="Center" />

    <DataItemTemplate>
        <dx:ASPxCheckBox
            ID="chkFSC"
            runat="server"
            AutoPostBack="true"
            Checked='<%# Convert.ToString(Eval("TVS_FSC_OVERRIDE")) == "1" %>'
            OnCheckedChanged="chkFSC_CheckedChanged">
        </dx:ASPxCheckBox>
    </DataItemTemplate>
</dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
    Caption="ARR OVERRIDE"
    VisibleIndex="5">

    <CellStyle HorizontalAlign="Center" />
    <HeaderStyle HorizontalAlign="Center" />

    <DataItemTemplate>
        <dx:ASPxCheckBox
            ID="chkARR"
            runat="server"
            AutoPostBack="true"
            Checked='<%# Convert.ToString(Eval("TVS_ARR_OVERRIDE")) == "1" %>'
            OnCheckedChanged="chkARR_CheckedChanged">
        </dx:ASPxCheckBox>
    </DataItemTemplate>
</dx:GridViewDataTextColumn>
                                </Columns>

                                <SettingsPager PageSize="10" />
                                <SettingsText EmptyDataRow="No data available yet." />
                            </dx:ASPxGridView>
                        </div>
                    </dx:ContentControl>
                </ContentCollection>
            </dx:TabPage>




            <dx:TabPage Text="TVS OVERRIDE ACCOUNTS" Name="TVS OVERRIDE ACCOUNTS">

                <ContentCollection>
                    <dx:ContentControl runat="server">


                        <div class="scan-card">
                            <div class="card-header">
                                <span class="card-title">TVS OVERRIDE ACCOUNTS ALL USERS</span>

                                <div style="display: flex; gap: 10px; align-items: center;">
                                    <dx:ASPxTextBox
                                        ID="txtSearchUserId"
                                        runat="server"
                                        Width="180px"
                                        NullText="Search User ID or Full Name">
                                    </dx:ASPxTextBox>

                                    <dx:ASPxButton
                                        ID="btnSearchUser"
                                        runat="server"
                                        Text="Search"
                                        AutoPostBack="True"
                                        CssClass="scan-search-btn"
                                        OnClick="btnSearchUser_Click" />

                                    <dx:ASPxButton
                                        ID="btnClearUserSearch"
                                        runat="server"
                                        Text="Clear"
                                        AutoPostBack="True"
                                        CssClass="scan-search-btn"
                                        OnClick="btnClearUserSearch_Click" />

                                    <dx:ASPxButton
                                        ID="btnAddUser"
                                        runat="server"
                                        Text="Add User"
                                        AutoPostBack="True"
                                        UseSubmitBehavior="false"
                                        Width="100%"
                                        CssClass="btnAdd"
                                        OnClick="btnAddUser_Click" />
                                </div>
                            </div>

                            <dx:ASPxGridView
                                ID="gvUsers"
                                runat="server"
                                Width="100%"
                                AutoGenerateColumns="False"
                                KeyFieldName="USER_ID"
                                OnPageIndexChanged="gvUsers_PageIndexChanged"
                                OnDataBinding="gvUsers_DataBinding">

                                <Columns>
                                    <dx:GridViewDataTextColumn
                                        FieldName="USER_ID"
                                        Caption="USER ID"
                                        VisibleIndex="0">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="FULLNAME"
                                        Caption="FULL NAME"
                                        VisibleIndex="1">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="LOCATION_CODE"
                                        Caption="LOCATION CODE"
                                        VisibleIndex="2">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="GROUP_ID"
                                        Caption="GROUP ID"
                                        VisibleIndex="3">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        FieldName="SECTION_CODE"
                                        Caption="SECTION CODE"
                                        VisibleIndex="4">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn
                                        Caption="ACTIVE"
                                        VisibleIndex="5">
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <DataItemTemplate>
                                            <dx:ASPxCheckBox
                                                ID="ActiveToggleCheckBox"
                                                runat="server"
                                                ToggleSwitchDisplayMode="Always"
                                                AutoPostBack="true"
                                                Checked='<%# Convert.ToString(Eval("ACTIVE")) == "1" %>'
                                                OnInit="ActiveToggleCheckBox_Init"
                                                OnCheckedChanged="ActiveToggleCheckBox_CheckedChanged">
                                            </dx:ASPxCheckBox>
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataDateColumn
                                        FieldName="DATE_CREATED"
                                        Caption="DATE CREATED"
                                        VisibleIndex="6">
                                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                        <CellStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </dx:GridViewDataDateColumn>
                                </Columns>

                                <SettingsPager PageSize="10" />
                                <SettingsText EmptyDataRow="No data available yet." />
                            </dx:ASPxGridView>
                        </div>

                        <div class="search-table">



                            <div class="search-item2" style="justify-content: flex-end;">

                                <dx:ASPxPopupControl
                                    ID="popupAddUser"
                                    runat="server"
                                    ClientInstanceName="popupAddUser"
                                    HeaderText="Add User"
                                    Width="350px"
                                    PopupHorizontalAlign="WindowCenter"
                                    PopupVerticalAlign="WindowCenter"
                                    Modal="True">
                                    <ContentCollection>
                                        <dx:PopupControlContentControl runat="server">
                                            <div style="padding: 15px;">
                                                <dx:ASPxComboBox
                                                    ID="cmbUserSelect"
                                                    runat="server"
                                                    Width="100%"
                                                    ValueField="USER_ID"
                                                    TextField="FULLNAME"
                                                    ValueType="System.String"
                                                    IncrementalFilteringMode="Contains"
                                                    DropDownStyle="DropDown">
                                                    <Columns>
                                                        <dx:ListBoxColumn FieldName="FULLNAME" Caption="Full Name" Width="180px" />
                                                        <dx:ListBoxColumn FieldName="USER_ID" Caption="User ID" Width="120px" />
                                                        <dx:ListBoxColumn FieldName="GROUP_ID" Caption="Group ID" Width="80px" />
                                                        <dx:ListBoxColumn FieldName="SECTION_CODE" Caption="Section" Width="80px" />
                                                    </Columns>
                                                </dx:ASPxComboBox>

                                                <br />
                                                <br />

                                                <dx:ASPxButton
                                                    ID="btnSaveUser"
                                                    runat="server"
                                                    Text="Add User"
                                                    AutoPostBack="True"
                                                    UseSubmitBehavior="false"
                                                    Width="100%"
                                                    CssClass="scan-search-btn"
                                                    OnClick="btnSaveUser_Click" />
                                            </div>
                                        </dx:PopupControlContentControl>
                                    </ContentCollection>
                                </dx:ASPxPopupControl>

                            </div>

                        </div>


                        <dx:ASPxPopupControl
                            ID="popupMessage"
                            runat="server"
                            ClientInstanceName="popupMessage"
                            HeaderText="Notification"
                            Width="320px"
                            PopupHorizontalAlign="WindowCenter"
                            PopupVerticalAlign="WindowCenter"
                            Modal="True"
                            CloseAction="CloseButton"
                            ShowCloseButton="True">
                            <ContentCollection>
                                <dx:PopupControlContentControl runat="server">
                                    <div style="padding: 20px; text-align: center;">
                                        <dx:ASPxLabel ID="lblPopupMessage" runat="server" Text="" />
                                    </div>
                                </dx:PopupControlContentControl>
                            </ContentCollection>
                        </dx:ASPxPopupControl>
                    </dx:ContentControl>
                </ContentCollection>


            </dx:TabPage>

        </TabPages>
    </dx:ASPxPageControl>

    <asp:SqlDataSource runat="server"
        ID="cmbLocationTypeDS"
        ConnectionString="<%$ ConnectionStrings:BIVAIS_CONSO_OracleDataAccessClient %>"
        ProviderName="<%$ ConnectionStrings:BIVAIS_CONSO_OracleDataAccessClient.ProviderName %>"
        SelectCommand="
        SELECT LOCATION_NAME
        FROM VIMS_PAYMENT.LOCATION_MSTR
        WHERE IP_ADDRESS IS NOT NULL
          AND USERNAME IS NOT NULL
          AND PASSWORD IS NOT NULL
          AND SERVER_TYPE = 'PRIMARY'
        ORDER BY LOCATION_NAME">
    </asp:SqlDataSource>



</asp:Content>
