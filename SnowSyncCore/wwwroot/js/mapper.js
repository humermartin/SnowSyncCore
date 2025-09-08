var userCoreSelection = [];
var intervalId;

$(document)
    .ready(function () {

        userCoreSelection = [];

        ResizeForm();

        $(window).on('resize', function () {
            ResizeForm();
        });

        $(".sidebar ul li a").click(function () {
            $(".sidebar ul li a").removeClass("active");
            $(".sidebar ul li").css("background-color", "transparent");
            $(this).addClass("active");
            $(this).parents('li').css("background-color", "#d7d7d7");
        });

        $(".customerColSelector").change(function () {
            GetColInfos(this);
            $("#saveConfiguration").show();
        });

        $("#btnTamUserSync").bind("click", function () {
            if ($('#collapseTamUserSync').is('.collapse:not(.show)')) {
                $("#btnRemedyUserSync").prop("disabled", true);
            } else {
                $("#btnRemedyUserSync").prop("disabled", false);
            }
        });

        $("#remedyUserGrid").on("click", "#clearStage", function (e) {

            var grid = $("#remedyUserGrid").data("kendoGrid");
            var ds = grid.dataSource.data();
            
            $.ajax({
                data: { stageId: ds[0].StageId },
                dataType: "json",
                type: "GET",
                url: "/UserSync/ClearStaging",
                contentType: "application/json",
                success: function (result) {
                    $("#remedyUserGrid").data("kendoGrid").dataSource.data([]);
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
            
        });

        $("#remedyUserGrid").on("click", "#deleteUserRecords", function (e) {

            $.ajax({
                type: "POST",
                url: "/UserSync/RemoveUserFromImport",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(userCoreSelection),
                dataType: "json",
                success: function (result) {
                    InitializeRemedyUserGrid(result);
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
            
            $("#deleteRecordsId").hide();
            $("#headerSelection-chb").prop("checked", false);
            userCoreSelection = [];
        });

        $("#remedyUserGrid").on("click", "#importToSnow", function (e) {
            e.preventDefault();
            
            var grid = $("#remedyUserGrid").data("kendoGrid");
            var ds = grid.dataSource.data();
            
            var usedServiceNowInstances = [];
            if ($("#a1kit").is(':checked')) {
                var snowInstanceKit = new Object();    
                snowInstanceKit.UsedInstance = "a1kit";
                usedServiceNowInstances.push(snowInstanceKit);
            }
            if ($("#a1int").is(':checked')) {
                var snowInstanceInt = new Object();
                snowInstanceInt.UsedInstance = "a1int";
                usedServiceNowInstances.push(snowInstanceInt);
            }
            if ($("#a1prod").is(':checked')) {
                var snowInstanceProd = new Object();
                snowInstanceProd.UsedInstance = "a1prod";
                usedServiceNowInstances.push(snowInstanceProd);
            }
            
            $.ajax({
                data: { stageId: ds[0].StageId, snowInstances: JSON.stringify(usedServiceNowInstances) },
                dataType: "json",
                type: "GET",
                url: "/UserSync/PostRemedyUserGrid",
                contentType: "application/json",
                success: function (result) {
                    
                },
                failure: function (xhr, status) {

                }
            });

            $("#deleteRecordsId").hide();
            $("#headerSelection-chb").prop("checked", false);
            userCoreSelection = [];
        });

        //cd sync
        $("#areaCorporateDirectorySync").on('click', function (e) {
            $("#sectionCorporateDirectory").show();
            $("#sectionTamUser").hide();
            $("#sectionRemedyUserSync").hide();
        });

        //tam sync
        $("#areaTamUserSync").on('click', function (e) {
            $("#sectionTamUser").show();
            $("#sectionCorporateDirectory").hide();
            $("#sectionRemedyUserSync").hide();
        });

        //remedy sync
        $("#areaRemedyUserSync").on('click', function (e) {
            $("#sectionRemedyUserSync").show();
            $("#sectionCorporateDirectory").hide();
            $("#sectionTamUser").hide();
        });
});

//a1 serivce now area
function searchSnowTable() {
    $("#snowTableDropDown").show();
}

function filterSnowTables() {
    var input, filter, ul, li, a, i;
    input = document.getElementById("searchTableInput");
    filter = input.value.toUpperCase();
    var div = document.getElementById("snowTableDropDown");
    a = div.getElementsByTagName("a");
    for (i = 0; i < a.length; i++) {
        var txtValue = a[i].textContent || a[i].innerText;
        if (txtValue.toUpperCase().indexOf(filter) > -1) {
            a[i].style.display = "";
        } else {
            a[i].style.display = "none";
        }
    }
}

//customer area
function searchCustomerTable() {
    $("#customerTableDropDown").show();
}

function filterCustomerTables() {
    var input, filter, ul, li, a, i;
    input = document.getElementById("searchCustTableInput");
    filter = input.value.toUpperCase();
    var div = document.getElementById("customerTableDropDown");
    a = div.getElementsByTagName("a");
    for (i = 0; i < a.length; i++) {
        var txtValue = a[i].textContent || a[i].innerText;
        if (txtValue.toUpperCase().indexOf(filter) > -1) {
            a[i].style.display = "";
        } else {
            a[i].style.display = "none";
        }
    }
}

function GetColInfos(object) {

    $.ajax({
        type: "POST",
        url: "/Mapping/GetColumnInfos",
        data: {
            custTable: $("#selectedCustomerTable").val(),
            colName: object.value
        },
        dataType: "json",
        success: function (result) {
            if (result !== null && result !== undefined) {
                $("#snowCol_MaxLength_" + object.id).text( result.maxLength);
                $("#snowCol_DataType_" + object.id).text( result.dataType);
            }
        },
        failure: function (xhr, status) {

        }
    });
}

//save changed or new configuration
function SaveMappingConfiguration() {

    var mappedObject = new Object();

    var customer = $("#selCustomerId option:selected").text();
    var snowTable = $("#selectedServiceNowTable").val();
    var custTable = $("#selectedCustomerTable").val();
    var custDropdowns = $("#custColumnDropDowns select");

    mappedObject.Customer = customer;
    mappedObject.SnowTable = snowTable;
    mappedObject.CustomerTable = custTable;
    
    var mappedColumns = [];
    custDropdowns.each(function (index) {
        if ($(this).val() !== "") {
            var mappingColumn = {};
            mappingColumn.ServiceNowColumn = $(this)[0].id;
            mappingColumn.CustomerColumn = $(this).val();

            mappedColumns.push(mappingColumn);
        }
        
    });

    mappedObject.MappedColumns = mappedColumns;

    $.ajax({
        type: "POST",
        url: "~/../../api/MapApi/PostMappingConfiguration",
        dataType: "json",
        contentType: "application/json",
        data: JSON.stringify(mappedObject),
        success: function (result) {
            if (result !== null && result !== undefined) {
                if (result.length > 0) {
                    var message = "";
                    for (var i = 0; i < result.length; i++) {
                        message += result[i].message + "\n";
                    }

                    $("#validateMapping").text(message);

                } else {
                    alertify.success("Configuration saved.");
                }
            } 
        },
        failure: function (xhr, status) {

        }
    });
}

function ConfigConstellationExists(object) {
    var mappedObject = new Object();

    var customer = $("#selCustomerId option:selected").text();
    var snowTable = $("#selectedServiceNowTable").val();
    
    mappedObject.Customer = customer;
    mappedObject.SnowTable = snowTable;
    mappedObject.CustomerTable = object[0].text;

    $.ajax({
        type: "POST",
        url: "~/../../api/MapApi/ConfigConstellationExists",
        dataType: "json",
        contentType: "application/json",
        data: JSON.stringify(mappedObject),
        success: function (result) {
            if (result !== null && result !== undefined) {
                if (result.length > 0) {
                    
                } else {
                    alertify.success("Success.");
                }
            }
        },
        failure: function (xhr, status) {

        }
    });
}

function UploadExcel() {

    // checking whether formData is available in browser  
    if (window.FormData !== undefined) {

        var fileUpload = $("#remedyExcelUpload").get(0);
        var files = fileUpload.files;

        // create FormData object  
        var fileData = new FormData();

        // looping over all files and add it to FormData object  
        for (var i = 0; i < files.length; i++) {
            fileData.append(files[i].name, files[i]);
        }

        $.ajax({
            url: "/UserSync/RemedyUploader/",
            type: "POST",
            contentType: false, 
            processData: false,
            data: fileData,
            success: function(result) {
                InitializeRemedyUserGrid(result);
            },
            error: function(err) {
                alert(err.statusText);
            }
        });
    };
};

//Load Snow table-grid
function InitializeRemedyUserGrid(remedyUserDataSource) {
    $("#remedyUserGrid").css("display", "block");

    $("#remedyUserGrid").kendoGrid({
        groupable: true,
        sortable: true,
        resizable: false,
        scrollable: true,
        height: 850,
        autoBind: false,
        toolbar: kendo.template($("#importToSnowKendoTemplate").html()),
        filterable: {
            operators: {
                string: {
                    eq: "Equal to",
                    neq: "Not equal to",
                    isnull: "Null",
                    isnotnull: "Not null",
                    contains: "Contains",
                    doesnotcontain: "Doesn't contain",
                    startswith: "Starts",
                    endswith: "Ends",
                    doesnotstartwith: "Does not start",
                    doesnotendwith: "Does not end",
                    isempty: "Empty",
                    isnotempty: "Not empty"
                }
            }
        },
        filterMenuInit: initFilterMenuRemedyUserGrid,
        pageable: {
            refresh: true,
            pageSizes: [10, 20, 30, 40, 50, 100, 150, 200, 300, 400, 500, 1000],
            previousNext: true,
            width: 160,
            buttonCount: 3,
            messages: {
                display: "{0} - {1} of {2} Users",
                itemsPerPage: "Users per Page",
                empty: "No Data",
                allPages: "All"
            }
        },
        dataSource: 
        {
            transport: {
                read: function (options) {
                    options.success(remedyUserDataSource);
                }
            },
            schema: {
                data: function (result) {
                    return result.RemedyUserList;
                },
                total: function (result) {
                    return result.RemedyUserListTotalCount;
                },
                model: {
                    fields: {
                        Selected: { type: "boolean", editable: false },
                        Id: { type: "string", editable: false },
                        StageId: { type: "string", editable: false },
                        Mandant: { type: "string", editable: false },
                        KumsNr: { type: "string", editable: false },
                        Company: { type: "string", editable: false },
                        SubCompany: { type: "string", editable: false },
                        LastName: { type: "string", editable: false },
                        FirstName: { type: "string", editable: false },
                        UserName: { type: "string", editable: false },
                        Department: { type: "string", editable: false },
                        DepartmentName: { type: "string", editable: false },
                        SubDepartment: { type: "string", editable: false },
                        CorporateAccount: { type: "string", editable: false },
                        Email: { type: "string", editable: false },
                        Group: { type: "string", editable: false },
                        CountryCode: { type: "string", editable: false },
                        Mobile: { type: "string", editable: false },
                        Phone: { type: "string", editable: false },
                        Zip: { type: "string", editable: false },
                        City: { type: "string", editable: false },
                        Street: { type: "string", editable: false },
                        Role: { type: "string", editable: false },
                        Language: { type: "string", editable: false },
                        Status: { type: "string", editable: false },
                        StatusMandant: { type: "string", editable: false },
                        UserClassification: { type: "string", editable: false },
                        ImportStartTimeA1Kit: { type: "string", editable: false },
                        ImportEndTimeA1Kit: { type: "string", editable: false },
                        ImportedA1Kit: { type: "boolean", editable: false },
                        ImportStartTimeA1Int: { type: "string", editable: false },
                        ImportEndTimeA1Int: { type: "string", editable: false },
                        ImportedA1Int: { type: "boolean", editable: false },
                        ImportStartTimeA1Prod: { type: "string", editable: false },
                        ImportEndTimeA1Prod: { type: "string", editable: false },
                        ImportedA1Prod: { type: "boolean", editable: false }
                    }
                }
            },
            change: function (e) {

                if (e.sender._pageSize > 10) {
                    localStorage.setItem("remedyUserGridPageSize", e.sender._pageSize);
                } else {
                    localStorage.setItem("remedyUserGridPageSize", 10);
                }
                e.preventDefault();
            },

            serverPaging: false,
            serverFiltering: false,
            serverSorting: false,
            pageSize: 30
        },
        editable: {
            confirmation: false
        },
        columns: [
            {
                field: "Selected",
                headerTemplate: '<input type="checkbox" id="headerSelection-chb" class="k-checkbox" onclick="SelectUnselectUserCore();" style="padding: 0;"><label class="k-checkbox-label" for="headerSelection-chb" style="font-weight: normal; text-align:center; padding: 0"></label>',
                attributes: { style: "text-align:right" },
                template: '<input type="checkbox" #= Selected ? \'checked="checked"\' : "" # id="userCore-chb_#= Id#" class="k-checkbox" onclick="SelectUnselectSingleUserCore($(this));" /><label class="k-checkbox-label" for="userCore-chb_#= Id#"></label>',
                width: 30,
                filterable: false,
                sortable: false,
                hidden: false
            }, {
                title: "a1Kit",
                attributes: { style: "text-align:center" },
                template: "#if (ImportStartTimeA1Kit == null) {# <span id='importState_a1kit_#=Id#' class='far fa-play-circle custForeground' title='Ready for import to instance a1kit' style='font-size: 16px;'></span> # } #",
                width: 60,
                filterable: false,
                sortable: true,
                hidden: true
            }, {
                title: "a1Int",
                attributes: { style: "text-align:center" },
                template: "#if (ImportStartTimeA1Int == null) {# <span id='importState_a1int_#=Id#' class='far fa-play-circle custForeground' title='Ready for import to instance a1int' style='font-size: 16px;'></span> # } #",
                width: 60,
                filterable: false,
                sortable: true,
                hidden: true
            }, {
                title: "a1Prod",
                attributes: { style: "text-align:center" },
                template: "#if (ImportStartTimeA1Prod == null) {# <span id='importState_a1prod_#=Id#' class='far fa-play-circle custForeground' title='Ready for import to instance a1prod' style='font-size: 16px;'></span> # } #",
                width: 60,
                filterable: false,
                sortable: true,
                hidden: true
            }, {
                field: "Id",
                hidden: true
            }, {
                field: "StageId",
                hidden: true
            }, {
                title: "Mandant",
                field: "Mandant",
                width: 150,
                filterable: true,
                sortable: true
            }, {
                field: "KumsNr",
                title: "KumsNr",
                width: 100,
                filterable: true,
                sortable: true
            }, {
                field: "Company",
                title: "Company",
                width: 150,
                filterable: true,
                sortable: true
            }, {
                field: "SubCompany",
                title: "SubCompany",
                width: 100,
                filterable: true,
                sortable: false
            }, {
                field: "LastName",
                title: "LastName",
                width: 100,
                filterable: true,
                sortable: true
            }, {
                field: "FirstName",
                title: "FirstName",
                width: 100,
                filterable: true,
                sortable: true
            }, {
                field: "UserName",
                title: "UserName",
                width: 150,
                filterable: true,
                sortable: true
            }, {
                field: "Department",
                title: "Department",
                width: 100,
                filterable: true,
                sortable: false
            }, {
                field: "DepartmentName",
                title: "DepartmentName",
                width: 100,
                filterable: true,
                sortable: false
            }, {
                field: "SubDepartment",
                title: "SubDepartment",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "CorporateAccount",
                title: "Corporate Account",
                width: 150,
                filterable: true,
                sortable: true
            }, {
                field: "Email",
                title: "Email",
                width: 200,
                filterable: true,
                sortable: true
            }, {
                field: "Group",
                title: "Group",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "CountryCode",
                title: "Country Code",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "Mobile",
                title: "Mobile",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "Phone",
                title: "Phone",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "Zip",
                title: "Zip",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "City",
                title: "City",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "Street",
                title: "Street",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "Role",
                title: "Role",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "Language",
                title: "Language",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "Status",
                title: "Status",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "StatusMandant",
                title: "Status Mandant",
                width: 120,
                filterable: true,
                sortable: false
            }, {
                field: "UserClassification",
                title: "User Classification",
                width: 120,
                filterable: true,
                sortable: false
            }, {
                field: "ImportStartTimeA1Kit",
                title: "Start A1Kit",
                template: "<span id='importStartTime_a1kit_#=Id#' style='font-size: 12px;'>#=ImportStartTimeA1Kit#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportEndTimeA1Kit",
                title: "End A1Kit",
                template: "<span id='importEndTime_a1kit_#=Id#' style='font-size: 12px;'>#=ImportEndTimeA1Kit#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportedA1Kit",
                title: "Imported A1Kit",
                template: "<span id='imported_a1kit_#=Id#' style='font-size: 12px;'>#=ImportedA1Kit#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportStartTimeA1Int",
                title: "Start A1Int",
                template: "<span id='importStartTime_a1int_#=Id#' style='font-size: 12px;'>#=ImportStartTimeA1Int#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportEndTimeA1Int",
                title: "End A1Int",
                template: "<span id='importEndTime_a1int_#=Id#' style='font-size: 12px;'>#=ImportEndTimeA1Int#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportedA1Int",
                title: "Imported A1Int",
                template: "<span id='imported_a1int_#=Id#' style='font-size: 12px;'>#=ImportedA1Int#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportStartTimeA1Prod",
                title: "Start A1Prod",
                template: "<span id='importStartTime_a1prod_#=Id#' style='font-size: 16px;'>#=ImportStartTimeA1Prod#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportEndTimeA1Prod",
                title: "End A1Prod",
                template: "<span id='importEndTime_a1prod_#=Id#' style='font-size: 16px;'>#=ImportEndTimeA1Prod#</span>",
                width: 180,
                filterabe: true,
                sortable: false,
                hidden: true
            }, {
                field: "ImportedA1Prd",
                title: "Imported A1Prod",
                template: "<span id='imported_a1prod_#=Id#' style='font-size: 12px;'>#=ImportedA1Prod#</span>",
                width: 180,
                filterable: true,
                sortable: false,
                hidden: true
            }
        ]
    }).data("kendoGrid");

    var databaseGrid = $("#remedyUserGrid").data("kendoGrid");
    databaseGrid.bind("dataBound", remedyUserGridDataBound);
    databaseGrid.dataSource.fetch();
}

function remedyUserGridDataBound(e) {

    var filter = this.dataSource.filter();
    this.thead.find(".k-header-column-menu.k-state-active").removeClass("k-state-active");
    if (filter) {
        var filteredMembers = {};
        setFilteredMembersRemedyUserGrid(filter, filteredMembers);
        this.thead.find("th[data-field]").each(function () {
            var cell = $(this);
            var filtered = filteredMembers[cell.data("field")];
            if (filtered) {
                cell.find(".k-header-column-menu").addClass("k-state-active");
            }
        });
    }
    CheckImportAvailable();
    ImportProcessInterval();
}
//Set filtered members
function setFilteredMembersRemedyUserGrid(filter, members) {
    if (filter.filters) {
        for (var i = 0; i < filter.filters.length; i++) {
            setFilteredMembersRemedyUserGrid(filter.filters[i], members);
        }
    }
    else {
        members[filter.field] = true;
    }
}

//init filter
function initFilterMenuRemedyUserGrid(e) {
    var firstDropDown = $('[data-bind="value: filters[0].operator"]').data('kendoDropDownList');
    $('button[type="submit"]').click(function (ev) {

        //reset filterselection
        var fieldType = getUserGridFieldType(e.sender.dataSource, e.field);

        if (firstDropDown.value() === 'eq' && fieldType === "date") {
            ev.preventDefault();
            var selectedDate = $('[data-role="datepicker"]').first().data('kendoDatePicker').value();

            if (!selectedDate) {
                $(ev.target).closest('[data-role="popup"]').data('kendoPopup').close();
                return;
            }

            var startOfFilterDateUf = new Date(selectedDate.getFullYear(), selectedDate.getMonth(), selectedDate.getDate());
            var startOfFilterDate = moment(startOfFilterDateUf).format('DD-MM-YYYY');

            var endOfFilterDateUf = new Date(selectedDate.getFullYear(), selectedDate.getMonth(), selectedDate.getDate(), 23, 59, 59);
            var endOfFilterDate = moment(endOfFilterDateUf).format('DD-MM-YYYY');

            var filter = {
                filters: [
                    { field: e.field, operator: "gte", value: startOfFilterDate },
                    { field: e.field, operator: "lte", value: endOfFilterDate }
                ]
            };
            e.sender.dataSource.filter(filter);
            $(ev.target).closest('[data-role="popup"]').data('kendoPopup').close();
            return;
        }
    });
}

function getUserGridFieldType(dataSource, field) {
    return dataSource.options.schema.model.fields[field].type;
}

//Select/Unselect clients from current page
function SelectUnselectUserCore() {
    var headerChecked = $("#headerSelection-chb").prop("checked");
    var dataSource = $("#remedyUserGrid").data("kendoGrid").dataSource;
    var filters = dataSource.filter();
    var allData = dataSource.data();
    var query = new kendo.data.Query(allData);
    var data = query.filter(filters).data;

    kendo.ui.progress($("#remedyUserGrid"), true);

    $.each(data, function (i, row) {
        var selUserCore = new Object();
        selUserCore.Id = row.Id;
        selUserCore.StageId = row.StageId;
        
        if (headerChecked) {
            $("#userCore-chb_" + row.Id).prop("checked", true);
            if (userCoreSelection.findIndex(x => x.Id === row.Id) < 0) {
                userCoreSelection.push(selUserCore);
            }
        } else {
            $("#userCore-chb_" + row.Id).prop("checked", false);
            if (userCoreSelection.findIndex(x => x.Id === row.Id) >= 0) {
                userCoreSelection = jQuery.grep(userCoreSelection, function (value) {
                    return value.Id !== row.Id;
                });
            }
        }
    });

    EnableRemoveUserVisibility();

    kendo.ui.progress($("#remedyUserGrid"), false);
}

//grid checkbox selection
function SelectUnselectSingleUserCore(object) {

    var selItem = object[0];
    kendo.ui.progress($("#remedyUserGrid"), true);

    var changedSelection = selItem.checked, row = selItem.closest("tr"),
        grid = $("#remedyUserGrid").data("kendoGrid"),
        userCoreItem = grid.dataItem(row);

    if (userCoreItem !== null && userCoreItem !== undefined) {
        var selUserCore = new Object();

        if (selItem.checked) {
            //add if id is not in list  
            if (userCoreSelection.findIndex(x => x.Id === userCoreItem.Id) < 0) {
                selUserCore.Id = userCoreItem.Id;
                selUserCore.StageId = userCoreItem.StageId;
                userCoreSelection.push(selUserCore);
            }
        } else {
            //remove id if it is in list
            if (userCoreSelection.findIndex(x => x.Id === userCoreItem.Id) >= 0) {
                userCoreSelection = jQuery.grep(userCoreSelection, function (value) {
                    return value.Id !== userCoreItem.Id;
                });
            }
        }
    }

    EnableRemoveUserVisibility();

    kendo.ui.progress($("#remedyUserGrid"), false);
}

function EnableRemoveUserVisibility() {
    if (userCoreSelection.length > 0) {
        $("#deleteRecordsId").show();
    } else {
        $("#deleteRecordsId").hide();
    }
}

function CheckImportAvailable() {

    var grid = $("#remedyUserGrid").data("kendoGrid");
    var columns = grid.options.columns;
    

    if ($("#a1kit").is(':checked') || $("#a1int").is(':checked') || $("#a1prod").is(':checked')) {
        $("#importToSnowId").show();
    } else {
        $("#importToSnowId").hide();
    }

    if ($("#a1kit").is(':checked')) {
        if (columns.length > 0) {
            for (var kitIndex = 0; kitIndex < columns.length; kitIndex++) {
                if (columns[kitIndex].title === "a1Kit" || columns[kitIndex].field === "ImportStartTimeA1Kit" || columns[kitIndex].field === "ImportEndTimeA1Kit" || columns[kitIndex].field === "ImportedA1Kit") { 
                    if (columns[kitIndex] !== undefined) {
                        grid.showColumn(kitIndex);
                    }
                }
            }
        }
    } else {
        if (columns.length > 0) {
            for (var kitIndexH = 0; kitIndexH < columns.length; kitIndexH++) {
                if (columns[kitIndexH].title === "a1Kit" || columns[kitIndexH].field === "ImportStartTimeA1Kit" || columns[kitIndexH].field === "ImportEndTimeA1Kit" || columns[kitIndexH].field === "ImportedA1Kit") { 
                    if (columns[kitIndexH] !== undefined) {
                        grid.hideColumn(kitIndexH);
                    }
                }
            }
        }
    }

    if ($("#a1int").is(':checked')) {
        if (columns.length > 0) {
            for (var intIndex = 0; intIndex < columns.length; intIndex++) {
                if (columns[intIndex].title === "a1Int" || columns[intIndex].field === "ImportStartTimeA1Int" || columns[intIndex].field === "ImportEndTimeA1Int" || columns[intIndex].field === "ImportedA1Int") { 
                    if (columns[intIndex] !== undefined) {
                        grid.showColumn(intIndex);
                    }
                    
                }
            }
        }
    } else {
        if (columns.length > 0) {
            for (var intIndexH = 0; intIndexH < columns.length; intIndexH++) {
                if (columns[intIndexH].title === "a1Int" || columns[intIndexH].field === "ImportStartTimeA1Int" || columns[intIndexH].field === "ImportEndTimeA1Int" || columns[intIndexH].field === "ImportedA1Int") { 
                    if (columns[intIndexH] !== undefined) {
                        grid.hideColumn(intIndexH);
                    }
                }
            }
        }
    }

    if ($("#a1prod").is(':checked')) {
        if (columns.length > 0) {
            for (var prodIndex = 0; prodIndex < columns.length; prodIndex++) {
                if (columns[prodIndex].title === "a1Prod" || columns[prodIndex].field === "ImportStartTimeA1Prod" || columns[prodIndex].field === "ImportEndTimeA1Prod" || columns[prodIndex].field === "ImportedA1Prod") {
                    if (columns[prodIndex] !== undefined) {
                        grid.showColumn(prodIndex);
                    }
                }
            }
        }
    } else {
        if (columns.length > 0) {
            for (var prodIndexH = 0; prodIndexH < columns.length; prodIndexH++) {
                if (columns[prodIndexH].title === "a1Prod" || columns[prodIndexH].field === "ImportStartTimeA1Prod" || columns[prodIndexH].field === "ImportEndTimeA1Prod" || columns[prodIndexH].field === "ImportedA1Prod") {
                    if (columns[prodIndexH] !== undefined) {
                        grid.hideColumn(prodIndexH);
                    }
                }
            }
        }
    }
}

//process interval
function ImportProcessInterval() {
    clearInterval(intervalId);

    var grid = $("#remedyUserGrid").data('kendoGrid');
    var currentPage = grid.dataSource.page();
    var currentPageSize = grid.dataSource.pageSize();
    var skip = (currentPage * currentPageSize) - currentPageSize;
    var ds = grid.dataSource.data();
    var stageId = ds[0].StageId;

    intervalId = window.setInterval(function () {
        UpdateImportProcess(stageId);
    }, 2500);
}

//update sync progress in interval
function UpdateImportProcess(stagingId) {

    $.ajax({
        data: { stageId: stagingId },
        dataType: "json",
        type: "GET",
        url: "/UserSync/UpdateImportProcess",
        contentType: "application/json",
        success: function (result) {
            if (result !== undefined && result !== "" && result !== null) {

                $.each(result.RemedyUserList, function (i, stagingUser) {
                    
                    //process state for instance a1kit
                    var elementImportProcessA1Kit = $("#importState_a1kit_" + stagingUser.Id);
                    var oldReRunClass = elementImportProcessA1Kit.attr("class");

                    if (stagingUser.ImportStartTimeA1Kit !== null && stagingUser.ImportEndTimeA1Kit == null) {
                        elementImportProcessA1Kit.removeClass(oldReRunClass).addClass('far fa-stop-circle');
                        elementImportProcessA1Kit.css({ 'color': 'red', 'font-size': '16px' });
                        elementImportProcessA1Kit.prop('title', 'Import process running');
                    }

                    if (stagingUser.ImportEndTimeA1Kit !== null && stagingUser.ImportErrorMessageA1Kit == null) {
                        elementImportProcessA1Kit.removeClass(oldReRunClass).addClass('far fa-check-circle');
                        elementImportProcessA1Kit.css({ 'color': 'green', 'font-size': '16px' });
                        elementImportProcessA1Kit.prop('title', 'Import process finished');
                    }

                    if (stagingUser.ImportEndTimeA1Kit !== null && stagingUser.ImportErrorMessageA1Kit != null) {
                        if (stagingUser.ImportErrorMessageA1Kit === 'User was already imported.') {
                            elementImportProcessA1Kit.removeClass(oldReRunClass).addClass('far fa-check-circle');
                            elementImportProcessA1Kit.css({ 'color': 'orange', 'font-size': '16px' });
                        } else {
                            elementImportProcessA1Kit.removeClass(oldReRunClass).addClass('far fa-question-circle');
                            elementImportProcessA1Kit.css({ 'color': 'red', 'font-size': '16px' });
                        }
                        elementImportProcessA1Kit.prop('title', stagingUser.ImportErrorMessageA1Kit);
                    }

                    var elementImportStartTimeA1Kit = $("#importStartTime_a1kit_" + stagingUser.Id);
                    var elementImportEndTimeA1Kit = $("#importEndTime_a1kit_" + stagingUser.Id);
                    if (stagingUser.ImportStartTimeA1Kit !== null) {
                        var a1KitImportStartTime = new Date(Date.parse(stagingUser.ImportStartTimeA1Kit));
                        elementImportStartTimeA1Kit.text(a1KitImportStartTime.getUTCDate() + "." + a1KitImportStartTime.getMonth() + "." + a1KitImportStartTime.getFullYear() + " " + a1KitImportStartTime.toLocaleTimeString('de-DE'));
                        elementImportStartTimeA1Kit.css({ 'font-size': '12px' });
                    } else {
                        elementImportStartTimeA1Kit.text("");
                    }
                    if (stagingUser.ImportEndTimeA1Kit !== null) {
                        var a1KitImportEndTime = new Date(Date.parse(stagingUser.ImportStartTimeA1Kit));
                        elementImportEndTimeA1Kit.text(a1KitImportEndTime.getUTCDate() + "." + a1KitImportEndTime.getMonth() + "." + a1KitImportEndTime.getFullYear() + " " + a1KitImportEndTime.toLocaleTimeString('de-DE'));
                        elementImportEndTimeA1Kit.css({ 'font-size': '12px' });
                    } else {
                        elementImportEndTimeA1Kit.text("");
                    }

                    var elementImportedA1Kit = $("#imported_a1kit_" + stagingUser.Id);
                    elementImportedA1Kit.text(stagingUser.ImportedA1Kit);

                    //process state for instance a1int
                    var elementImportProcessA1Int = $("#importState_a1int_" + stagingUser.Id);
                    var oldReRunClassA1Int = elementImportProcessA1Int.attr("class");

                    if (stagingUser.ImportStartTimeA1Int !== null && stagingUser.ImportEndTimeA1Int == null) {
                        elementImportProcessA1Int.removeClass(oldReRunClassA1Int).addClass('far fa-stop-circle');
                        elementImportProcessA1Int.css({ 'color': 'red', 'font-size': '16px' });
                        elementImportProcessA1Int.prop('title', 'Import process running');
                    }

                    if (stagingUser.ImportEndTimeA1Int !== null && stagingUser.ImportErrorMessageA1Int == null) {
                        elementImportProcessA1Int.removeClass(oldReRunClassA1Int).addClass('far fa-check-circle');
                        elementImportProcessA1Int.css({ 'color': 'green', 'font-size': '16px' });
                        elementImportProcessA1Int.prop('title', 'Import process finished');
                    }

                    if (stagingUser.ImportEndTimeA1Int !== null && stagingUser.ImportErrorMessageA1Int != null) {
                        if (stagingUser.ImportErrorMessageA1Int === 'User was already imported.') {
                            elementImportProcessA1Int.removeClass(oldReRunClassA1Int).addClass('far fa-check-circle');
                            elementImportProcessA1Int.css({ 'color': 'orange', 'font-size': '16px' });
                        } else {
                            elementImportProcessA1Int.removeClass(oldReRunClassA1Int).addClass('far fa-question-circle');
                            elementImportProcessA1Int.css({ 'color': 'red', 'font-size': '16px' });
                        }
                        elementImportProcessA1Int.prop('title', stagingUser.ImportErrorMessageA1Int);
                    }

                    var elementImportStartTimeA1Int = $("#importStartTime_a1int_" + stagingUser.Id);
                    var elementImportEndTimeA1Int = $("#importEndTime_a1int_" + stagingUser.Id);
                    if (stagingUser.ImportStartTimeA1Int !== null) {
                        var a1IntImportStartTime = new Date(Date.parse(stagingUser.ImportStartTimeA1Int));
                        elementImportStartTimeA1Int.text(a1IntImportStartTime.getUTCDate() + "." + a1IntImportStartTime.getMonth() + "." + a1IntImportStartTime.getFullYear() + " " + a1IntImportStartTime.toLocaleTimeString('de-DE'));
                        elementImportStartTimeA1Int.css({ 'font-size': '12px' });
                    } else {
                        elementImportStartTimeA1Int.text("");
                    }
                    if (stagingUser.ImportEndTimeA1Int !== null) {
                        var a1IntImportEndTime = new Date(Date.parse(stagingUser.ImportEndTimeA1Int));
                        elementImportEndTimeA1Int.text(a1IntImportEndTime.getUTCDate() + "." + a1IntImportEndTime.getMonth() + "." + a1IntImportEndTime.getFullYear() + " " + a1IntImportEndTime.toLocaleTimeString('de-DE'));
                        elementImportEndTimeA1Int.css({ 'font-size': '12px' });
                    } else {
                        elementImportEndTimeA1Int.text("");
                    }

                    var elementImportedA1Int = $("#imported_a1int_" + stagingUser.Id);
                    elementImportedA1Int.text(stagingUser.ImportedA1Int);

                    //process state for instance a1prod
                    var elementImportProcessA1Prod = $("#importState_a1prod_" + stagingUser.Id);
                    var oldReRunClassA1Prod = elementImportProcessA1Prod.attr("class");

                    if (stagingUser.ImportStartTimeA1Prod !== null && stagingUser.ImportEndTimeA1Prod == null) {
                        elementImportProcessA1Prod.removeClass(oldReRunClassA1Prod).addClass('far fa-stop-circle');
                        elementImportProcessA1Prod.css({ 'color': 'red', 'font-size': '16px' });
                        elementImportProcessA1Prod.prop('title', 'Import process running');
                    }

                    if (stagingUser.ImportEndTimeA1Prod !== null && stagingUser.ImportErrorMessageA1Prod == null) {
                        elementImportProcessA1Prod.removeClass(oldReRunClassA1Prod).addClass('far fa-check-circle');
                        elementImportProcessA1Prod.css({ 'color': 'green', 'font-size': '16px' });
                        elementImportProcessA1Prod.prop('title', 'Import process finished');
                    }

                    if (stagingUser.ImportEndTimeA1Prod !== null && stagingUser.ImportErrorMessageA1Prod != null) {
                        if (stagingUser.ImportErrorMessageA1Prod === 'User was already imported.') {
                            elementImportProcessA1Prod.removeClass(oldReRunClassA1Prod).addClass('far fa-check-circle');
                            elementImportProcessA1Prod.css({ 'color': 'orange', 'font-size': '16px' });
                        } else {
                            elementImportProcessA1Prod.removeClass(oldReRunClassA1Prod).addClass('far fa-question-circle');
                            elementImportProcessA1Prod.css({ 'color': 'red', 'font-size': '16px' });
                        }
                        elementImportProcessA1Prod.prop('title', stagingUser.ImportErrorMessageA1Prod);
                    }

                    var elementImportStartTimeA1Prod = $("#importStartTime_a1prod_" + stagingUser.Id);
                    var elementImportEndTimeA1Prod = $("#importEndTime_a1prod_" + stagingUser.Id);
                    if (stagingUser.ImportStartTimeA1Prod !== null) {
                        var a1ProdImportStartTime = new Date(Date.parse(stagingUser.ImportStartTimeA1Prod));
                        elementImportStartTimeA1Prod.text(a1ProdImportStartTime.getUTCDate() + "." + a1ProdImportStartTime.getMonth() + "." + a1ProdImportStartTime.getFullYear() + " " + a1ProdImportStartTime.toLocaleTimeString('de-DE'));
                        elementImportStartTimeA1Prod.css({ 'font-size': '12px' });
                    } else {
                        elementImportStartTimeA1Prod.text("");
                    }
                    if (stagingUser.ImportEndTimeA1Prod !== null) {
                        var a1ProdImportEndTime = new Date(Date.parse(stagingUser.ImportEndTimeA1Prod));
                        elementImportEndTimeA1Prod.text(a1ProdImportEndTime.getUTCDate() + "." + a1ProdImportEndTime.getMonth() + "." + a1ProdImportEndTime.getFullYear() + " " + a1ProdImportEndTime.toLocaleTimeString('de-DE'));
                        elementImportEndTimeA1Prod.css({ 'font-size': '12px' });
                    } else {
                        elementImportEndTimeA1Prod.text("");
                    }

                    var elementImportedA1Prod = $("#imported_a1prod_" + stagingUser.Id);
                    elementImportedA1Prod.text(stagingUser.ImportedA1Prod);
                });
            }
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}

function ResizeForm() {

    var browserHeight = $(window).height() - $("#footerSection").height() - $(".navbar").height() - 140;

    //set dynmamic height for User-Sync view
    $("#sectionCorporateDirectory").height(browserHeight);
    $("#sectionTamUser").height(browserHeight);
    $("#sectionRemedyUserSync").height(browserHeight);
}

function LoadStage() {
    var stageId = $("#stageIdSelect option:selected").val();
    
    $.ajax({
        data: { stageId: stageId },
        dataType: "json",
        type: "GET",
        url: "/UserSync/LoadStaging",
        contentType: "application/json",
        success: function (result) {
            InitializeRemedyUserGrid(result);
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}