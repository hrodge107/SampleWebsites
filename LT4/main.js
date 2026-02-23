function showForm(formType) {
    document.getElementById('addContainer').style.display = 'none';
    document.getElementById('deleteContainer').style.display = 'none';
    document.getElementById('updateContainer').style.display = 'none';

    var buttons = document.querySelectorAll('.toggle');
    buttons.forEach(function (btn) {
        btn.classList.remove('active');
  });

    if (formType === 'add') {
        document.getElementById('addContainer').style.display = 'flex';
        document.getElementById('btnShowAdd').classList.add('active');

    } else if (formType === 'delete') {
        document.getElementById('deleteContainer').style.display = 'flex';
        document.getElementById('btnShowDelete').classList.add('active');

    } else if (formType === 'update') {
        document.getElementById('updateContainer').style.display = 'flex';
        document.getElementById('btnShowUpdate').classList.add('active');
    }
}

var confirmCallback = null;

function showConfirmModal(message, onConfirm) {
    var modal = document.getElementById('confirmModal');
    var messageElement = document.getElementById('confirmMessage');
    
 messageElement.innerHTML = message;
    modal.style.display = 'block';
    confirmCallback = onConfirm;
}

function closeConfirmModal() {
    var modal = document.getElementById('confirmModal');
  modal.style.display = 'none';
    confirmCallback = null;
}

function confirmAction() {
    if (confirmCallback) {
        confirmCallback();
    }
    closeConfirmModal();
}

function confirmDelete() {
    var dropdown = document.getElementById('ddlProductNameDelete');
    var selectedText = dropdown.options[dropdown.selectedIndex].text;
    
if (dropdown.value === "0") {
        return false;
    }
    
    var message = "Are you sure you want to delete <strong>" + selectedText + "</strong>?";
    
    showConfirmModal(message, function() {
        var form = document.getElementById('mainFormBody');
        var deleteButton = document.getElementById('btnDeleteByRecord');
        
        var hiddenField = document.createElement('input');
  hiddenField.type = 'hidden';
     hiddenField.name = '__CONFIRMDELETE';
        hiddenField.value = 'true';
        form.appendChild(hiddenField);
        
        deleteButton.onclick = null;
      deleteButton.click();
    });
    
    return false;
}

function confirmDeleteLatest() {
    var message = "Are you sure you want to delete the <strong>latest record</strong>?";

    showConfirmModal(message, function () {
        var form = document.getElementById('mainFormBody');
        var deleteButton = document.getElementById('btnDelete');

    var hiddenField = document.createElement('input');
        hiddenField.type = 'hidden';
    hiddenField.name = '__CONFIRMDELETELATEST';
        hiddenField.value = 'true';
        form.appendChild(hiddenField);

        deleteButton.onclick = null;
     deleteButton.click();
    });

  return false;
}

function confirmUpdate() {
    var dropdown = document.getElementById('ddlProductNameUpdate');
  var selectedText = dropdown.options[dropdown.selectedIndex].text;
    var newName = document.getElementById('txtEditName').value;
    var newDes = document.getElementById('txtEditDes').value;
    var newQty = document.getElementById('txtEditQuantity').value;
 
    if (dropdown.value === "0" || !newName || !newDes || !newQty) {
        return true;
    }
    
    var message = "Are you sure to update <strong>" + selectedText + "</strong> to:<br/><br/>" +
        "<strong>Name:</strong> " + newName + "<br/>" +
        "<strong>Description:</strong> " + newDes + "<br/>" +
        "<strong>Quantity:</strong> " + newQty + "?";
    
    showConfirmModal(message, function() {
        var form = document.getElementById('mainFormBody');
        var updateButton = document.getElementById('btnSubmitUpdate');
        
        var hiddenField = document.createElement('input');
        hiddenField.type = 'hidden';
        hiddenField.name = '__CONFIRMUPDATE';
      hiddenField.value = 'true';
        form.appendChild(hiddenField);
        
        updateButton.onclick = null;
   updateButton.click();
    });
    
 return false;
}


// Email Page Functions
function confirmDeleteUser() {
    var dropdown = document.getElementById('ddlUserNameDelete');
    var selectedText = dropdown.options[dropdown.selectedIndex].text;
    
    if (dropdown.value === "0") {
        return false;
    }
    
    var message = "Are you sure you want to delete <strong>" + selectedText + "</strong>?";
    
  showConfirmModal(message, function() {
        var form = document.getElementById('mainFormBody');
        var deleteButton = document.getElementById('btnDeleteByRecord');
        
        var hiddenField = document.createElement('input');
        hiddenField.type = 'hidden';
        hiddenField.name = '__CONFIRMDELETEUSER';
        hiddenField.value = 'true';
        form.appendChild(hiddenField);
     
        deleteButton.onclick = null;
        deleteButton.click();
    });
    
    return false;
}

function confirmDeleteLatestUser() {
    var message = "Are you sure you want to delete the <strong>latest record</strong>?";

    showConfirmModal(message, function () {
        var form = document.getElementById('mainFormBody');
        var deleteButton = document.getElementById('btnDelete');

        var hiddenField = document.createElement('input');
        hiddenField.type = 'hidden';
        hiddenField.name = '__CONFIRMDELETELATESUSER';
        hiddenField.value = 'true';
        form.appendChild(hiddenField);

        deleteButton.onclick = null;
        deleteButton.click();
    });

    return false;
}

function confirmUpdateUser() {
    var dropdown = document.getElementById('ddlUserNameUpdate');
    var selectedText = dropdown.options[dropdown.selectedIndex].text;
    var newName = document.getElementById('txtEditName').value;
    var newAge = document.getElementById('txtEditAge').value;
    var newEmail = document.getElementById('txtEditEmail').value;
    var newGender = document.getElementById('rbEditMale').checked ? "Male" : "Female";
    
    if (dropdown.value === "0" || !newName || !newAge || !newEmail) {
        return true;
    }
    
    var message = "Are you sure to update <strong>" + selectedText + "</strong> to:<br/><br/>" +
        "<strong>Name:</strong> " + newName + "<br/>" +
        "<strong>Age:</strong> " + newAge + "<br/>" +
        "<strong>Email:</strong> " + newEmail + "<br/>" +
        "<strong>Gender:</strong> " + newGender + "?";
    
    showConfirmModal(message, function() {
        var form = document.getElementById('mainFormBody');
        var updateButton = document.getElementById('btnSubmitUpdate');
     
        var hiddenField = document.createElement('input');
        hiddenField.type = 'hidden';
        hiddenField.name = '__CONFIRMUPDATEUSER';
        hiddenField.value = 'true';
        form.appendChild(hiddenField);
        
        updateButton.onclick = null;
        updateButton.click();
    });
    
    return false;
}