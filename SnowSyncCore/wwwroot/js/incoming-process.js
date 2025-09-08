$(document)
    .ready(function () {

        LoadIncomingProcesses();

    });


function LoadIncomingProcesses() {
    $("#incomingProcess").css("display", "block");

    $("#incomingProcess").kendoGrid({
        groupable: true,
        sortable: true,
        resizable: false,
        scrollable: true,
        height: 650,
        autoBind: false,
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
        filterMenuInit: initFilterMenuIncProcessGrid,
        pageable: {
            refresh: true,
            pageSizes: [500, 1000],
            previousNext: true,
            width: 160,
            buttonCount: 3,
            messages: {
                display: "{0} - {1} of {2} Incoming Processes",
                itemsPerPage: "Processes per Page",
                empty: "No Data",
                allPages: "All"
            }
        },
        dataSource:
        {
            transport: {
                read: {
                    url: "/AssetSync/GetIncomingProcesses",
                    dataType: "json",
                    contentType: "application/json",
                    type: 'GET'

                }
            },
            error: function (e) {

                alert(e);
            },
            schema: {
                data: function (result) {
                    return result.IncomingMessageList;
                },
                total: function (result) {
                    return result.IncomingMessageCount;
                },
                model: {
                    fields: {
                        Id: { type: "number", editable: false },
                        JsonMessage: { type: "string", editable: false },
                        ClassName: { type: "string", editable: false },
                        ProcessingMessage: { type: "string", editable: false },
                        Status: { type: "number", editable: false },
                        Customer: { type: "string", editable: false },
                        Created: { type: "date", editable: false }
                    }
                }
            },
            change: function (e) {

                if (e.sender._pageSize > 10) {
                    localStorage.setItem("syncGridPageSize", e.sender._pageSize);
                } else {
                    localStorage.setItem("syncGridPageSize", 10);
                }
                e.preventDefault();
            },

            serverPaging: false,
            serverFiltering: false,
            serverSorting: true,
            pageSize: 30
        },
        editable: true,
        columns: [
            {
                field: "Id",
                hidden: true
            }, {
                field: "JsonMessage",
                title: "JsonMessage",
                width: 65,
                filterable: true,
                sortable: false
            }, {
                field: "ClassName",
                title: "ClassName",
                width: 60,
                filterable: true,
                sortable: false
            }, {
                field: "ProcessingMessage",
                title: "ProcessingMessage",
                width: 150,
                filterable: true,
                sortable: false
            }, {
                field: "Status",
                title: "Status",
                width: 25,
                filterable: true,
                sortable: false
            }, {
                field: "Customer",
                title: "Customer",
                width: 35,
                filterable: true,
                sortable: false
                
            }, {
                field: "Created",
                title: "Created",
                width: 50,
                filterable: true,
                sortable: false
            }        ]
    }).data("kendoGrid");

    var incProcessGrid = $("#incomingProcess").data("kendoGrid");
    incProcessGrid.bind("dataBound", incProcessGridDataBound);
    incProcessGrid.dataSource.fetch();
}

function incProcessGridDataBound(e) {

    var filter = this.dataSource.filter();
    this.thead.find(".k-header-column-menu.k-state-active").removeClass("k-state-active");
    if (filter) {
        var filteredMembers = {};
        setFilteredMembers(filter, filteredMembers);
        this.thead.find("th[data-field]").each(function () {
            var cell = $(this);
            var filtered = filteredMembers[cell.data("field")];
            if (filtered) {
                cell.find(".k-header-column-menu").addClass("k-state-active");
            }
        });
    }
}
//Set filtered members
function setFilteredMembers(filter, members) {
    if (filter.filters) {
        for (var i = 0; i < filter.filters.length; i++) {
            setFilteredMembers(filter.filters[i], members);
        }
    }
    else {
        members[filter.field] = true;
    }
}

//init filter
function initFilterMenuIncProcessGrid(e) {
    var firstDropDown = $('[data-bind="value: filters[0].operator"]').data('kendoDropDownList');
    $('button[type="submit"]').click(function (ev) {

        //reset filterselection
        var fieldType = getFieldType(e.sender.dataSource, e.field);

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

function getFieldType(dataSource, field) {
    return dataSource.options.schema.model.fields[field].type;
}

