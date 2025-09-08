$(document)
    .ready(function () {

        ResizeSettingsForm();

        $(window).on('resize', function () {
            ResizeSettingsForm();
        });

        $("#snowInstanceProd, #snowInstanceInt, #snowInstanceKit")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {
                    
                }
            });

        $("#enableDisableAllUpdate")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {
                    SetUpdateMasterDataCheckBoxes(state);
                }
            });

        $("#enableDisableAllCreate")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {
                    SetCreateMasterDataCheckBoxes(state);
                }
            });

        $("#custUserUpdateAllowed, #custUserCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {
                    
                }
            });

        $("#custManufactererUpdateAllowed, #custManufactererCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custCostCenterUpdateAllowed, #custCostCenterCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custLocationUpdateAllowed, #custLocationCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custProductModelUpdateAllowed, #custProductModelCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custProductCategoryUpdateAllowed, #custProductCategoryCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custStockRoomUpdateAllowed, #custStockRoomCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custAssetUpdateAllowed, #custAssetCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custPurchaseOrderUpdateAllowed, #custPurchaseOrderCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custPurchaseOrderLineItemUpdateAllowed, #custPurchaseOrderLineItemCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custReceivingSlipUpdateAllowed, #custReceivingSlipCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#custReceivingSlipLineUpdateAllowed, #custReceivingSlipLineCreateAllowed")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });

        $("#interfaceMonitoring")
            .bootstrapSwitch({
                onSwitchChange: function (e, state) {

                }
            });
        
        $("#tamCustMasterDataSet").hide();

        $("#appSettingTabstrip").kendoTabStrip({
            animation: {
                open: {
                    effects: "fadeIn"
                }
            }
        });

        //general
        $("#areaGeneral").on('click', function (e) {
            $("#sectionGeneral").show();
            $("#sectionNotification").hide();
            $("#sectionTamImport").hide();
        });

        //notification
        $("#areaNotification").on('click', function (e) {
            $("#sectionNotification").show();
            $("#sectionGeneral").hide();
            $("#sectionTamImport").hide();
        });

        //tam import
        $("#areaTamImport").on('click', function (e) {
            $("#sectionTamImport").show();
            $("#sectionGeneral").hide();
            $("#sectionNotification").hide();
        });
    });

function TamCustomerOnChange() {
    if ($("#tamCustomerSelect option:selected").text() !== "") {
        var customerId = $("#tamCustomerSelect option:selected").val();
        $("#selCustomer").text($("#tamCustomerSelect option:selected").text());
        $("#selectedCustomerId").val(customerId);

        $.ajax({
            type: "POST",
            url: "/Manage/GetMasterDataSettings",
            data: {
                customerId: customerId
            },
            dataType: "json",
            success: function (result) {
                if (result !== null && result !== undefined) {
                    $("#custUserUpdateAllowed").bootstrapSwitch('state', result.UserUpdateAllowed);
                    $("#custUserCreateAllowed").bootstrapSwitch('state', result.UserCreateAllowed);
                    $("#custManufactererUpdateAllowed").bootstrapSwitch('state', result.ManufactererUpdateAllowed);
                    $("#custManufactererCreateAllowed").bootstrapSwitch('state', result.ManufactererCreateAllowed);
                    $("#custCostCenterUpdateAllowed").bootstrapSwitch('state', result.CostCenterUpdateAllowed);
                    $("#custCostCenterCreateAllowed").bootstrapSwitch('state', result.CostCenterCreateAllowed);
                    $("#custLocationUpdateAllowed").bootstrapSwitch('state', result.LocationUpdateAllowed);
                    $("#custLocationCreateAllowed").bootstrapSwitch('state', result.LocationCreateAllowed);
                    $("#custProductModelUpdateAllowed").bootstrapSwitch('state', result.ProductModelUpdateAllowed);
                    $("#custProductModelCreateAllowed").bootstrapSwitch('state', result.ProductModelCreateAllowed);
                    $("#custProductCategoryUpdateAllowed").bootstrapSwitch('state', result.ProductCategoryUpdateAllowed);
                    $("#custProductCategoryCreateAllowed").bootstrapSwitch('state', result.ProductCategoryCreateAllowed);
                    $("#custStockRoomUpdateAllowed").bootstrapSwitch('state', result.StockRoomUpdateAllowed);
                    $("#custStockRoomCreateAllowed").bootstrapSwitch('state', result.StockRoomCreateAllowed);
                    $("#custAssetUpdateAllowed").bootstrapSwitch('state', result.AssetUpdateAllowed);
                    $("#custAssetCreateAllowed").bootstrapSwitch('state', result.AssetCreateAllowed);
                    $("#custPurchaseOrderUpdateAllowed").bootstrapSwitch('state', result.PurchaseOrderUpdateAllowed);
                    $("#custPurchaseOrderCreateAllowed").bootstrapSwitch('state', result.PurchaseOrderCreateAllowed);
                    $("#custPurchaseOrderLineItemUpdateAllowed").bootstrapSwitch('state', result.PurchaseOrderLineItemUpdateAllowed);
                    $("#custPurchaseOrderLineItemCreateAllowed").bootstrapSwitch('state', result.PurchaseOrderLineItemCreateAllowed);
                    $("#custReceivingSlipUpdateAllowed").bootstrapSwitch('state', result.ReceivingSlipUpdateAllowed);
                    $("#custReceivingSlipCreateAllowed").bootstrapSwitch('state', result.ReceivingSlipCreateAllowed);
                    $("#custReceivingSlipLineUpdateAllowed").bootstrapSwitch('state', result.ReceivingSlipLineUpdateAllowed);
                    $("#custReceivingSlipLineCreateAllowed").bootstrapSwitch('state', result.ReceivingSlipLineCreateAllowed);
                } else {
                    $("#custUserUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custUserCreateAllowed").bootstrapSwitch('state', false);
                    $("#custManufactererUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custManufactererCreateAllowed").bootstrapSwitch('state', false);
                    $("#custCostCenterUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custCostCenterCreateAllowed").bootstrapSwitch('state', false);
                    $("#custLocationUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custLocationCreateAllowed").bootstrapSwitch('state', false);
                    $("#custProductModelUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custProductModelCreateAllowed").bootstrapSwitch('state', false);
                    $("#custProductCategoryUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custProductCategoryCreateAllowed").bootstrapSwitch('state', false);
                    $("#custStockRoomUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custStockRoomCreateAllowed").bootstrapSwitch('state', false);
                    $("#custAssetUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custAssetCreateAllowed").bootstrapSwitch('state', false);
                    $("#custPurchaseOrderUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custPurchaseOrderCreateAllowed").bootstrapSwitch('state', false);
                    $("#custPurchaseOrderLineItemUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custPurchaseOrderLineItemCreateAllowed").bootstrapSwitch('state', false);
                    $("#custReceivingSlipUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custReceivingSlipCreateAllowed").bootstrapSwitch('state', false);
                    $("#custReceivingSlipLineUpdateAllowed").bootstrapSwitch('state', false);
                    $("#custReceivingSlipLineCreateAllowed").bootstrapSwitch('state', false);
                }
                $("#tamCustMasterDataSet").show();
            },
            failure: function (xhr, status) {

            }
        });
    } else {
        $("#tamCustMasterDataSet").hide();
    }
}

//set checkbox masterdata flags true/false
function SetUpdateMasterDataCheckBoxes(flag) {
    $("#custUserUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custManufactererUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custCostCenterUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custLocationUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custProductModelUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custProductCategoryUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custStockRoomUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custAssetUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custPurchaseOrderUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custPurchaseOrderLineItemUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custReceivingSlipUpdateAllowed").bootstrapSwitch('state', flag);
    $("#custReceivingSlipLineUpdateAllowed").bootstrapSwitch('state', flag);
}


function SetCreateMasterDataCheckBoxes(flag) {
    $("#custUserCreateAllowed").bootstrapSwitch('state', flag);
    $("#custManufactererCreateAllowed").bootstrapSwitch('state', flag);
    $("#custCostCenterCreateAllowed").bootstrapSwitch('state', flag);
    $("#custLocationCreateAllowed").bootstrapSwitch('state', flag);
    $("#custProductModelCreateAllowed").bootstrapSwitch('state', flag);
    $("#custProductCategoryCreateAllowed").bootstrapSwitch('state', flag);
    $("#custStockRoomCreateAllowed").bootstrapSwitch('state', flag);
    $("#custAssetCreateAllowed").bootstrapSwitch('state', flag);
    $("#custPurchaseOrderCreateAllowed").bootstrapSwitch('state', flag);
    $("#custPurchaseOrderLineItemCreateAllowed").bootstrapSwitch('state', flag);
    $("#custReceivingSlipCreateAllowed").bootstrapSwitch('state', flag);
    $("#custReceivingSlipLineCreateAllowed").bootstrapSwitch('state', flag);
}


function ResizeSettingsForm() {

    var browserHeight = $(window).height() - $("#footerSection").height() - $(".navbar").height() - 140;

    //set dynmamic height for User-Sync view
    $("#sectionGeneral").height(browserHeight);
    $("#sectionNotification").height(browserHeight);
    $("#sectionTamImport").height(browserHeight);
}