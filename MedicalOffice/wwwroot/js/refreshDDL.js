// Reusable refresh routine for SelectLists

// Parameters:
// ddl_ID        - ID of the Select to refresh.
// URI           - /controller/action/... to call to get a new SelectList as JSON.
// showNoDataMsg - Boolean indicating whether to clear all options and show a
//                 NO DATA message if no data is returned.
//                 Otherwise, it leaves the original values in place.
// noDataMsg     - String value to display if no data is returned.
// addDefault    - Boolean indicating whether to add a default/prompt
//                 option at the top of the list.
// defaultText   - String value to display as the default/prompt value.
// fadeOutIn     - Boolean for visual effect after refresh.

//DropDown list, Controller Action, Data messages, defualtm, customize, visual effect
function refreshDDL(ddl_ID, URI, showNoDataMsg, noDataMsg, addDefault, defaultText, fadeOutIn) {

    var theDDL = $("#" + ddl_ID);

    $(function () {

        $.getJSON(URI, function (data) {

            if (data !== null && !jQuery.isEmptyObject(data)) {

                theDDL.empty(); //Remove all existing options from the dropdown list

                if (addDefault) { //Add a default option to the dropdown list if true

                    if (defaultText == null || jQuery.isEmptyObject(defaultText)) {
                        defaultText = 'Select'
                    };

                    theDDL.append($('<option/>', {
                        value: "",
                        text: defaultText
                    }));
                } //This is a reuasable drp down for different slect lis, and if the user does not put anything in, the defaault text is displayed withput any value

                $.each(data, function (index, item) {

                    theDDL.append($('<option/>', {
                        value: item.value, //ID
                        text: item.text, //NAme
                        selected: item.selected //Whether or not is is selected
                    }));


                    // Loop through the data returned from the server and append each item
                    // as an option in the dropdown, including its value, display text,
                    // and whether it should be selected.
                });

                theDDL.trigger("chosen:updated"); //Explain

            } else {

                if (showNoDataMsg) { //Incase there is no data returned, show a message to the user

                    theDDL.empty();

                    if (noDataMsg == null || jQuery.isEmptyObject(noDataMsg)) {
                        noDataMsg = 'No Matching Data'
                    };

                    theDDL.append($('<option/>', {
                        value: null,
                        text: noDataMsg
                    }));

                    theDDL.trigger("chosen:updated");
                }
            }
        });
    });

    if (fadeOutIn) { //Optional visual effect to fade out and fade in the dropdown list after it has been refreshed.

        theDDL.fadeToggle(400, function () {
            theDDL.fadeToggle(400);
        });

    }

    return;
}
