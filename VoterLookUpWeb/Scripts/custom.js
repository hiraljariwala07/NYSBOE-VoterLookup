function emptystring(inputstring) {

    if (inputstring.trim().length === 0) {
        return true;
    }
    else {
        return false;
    }
}

function ContainAtoZSpecialchar(str) {

    var pattern = new RegExp("^([a-zA-Z \'\-]+)$");
    return pattern.test(str);
}
function containsNumbers(str) {
    return /\d/.test(str);
}

function CheckDate(str) {
   
    var pattern = new RegExp("((0[13578]|1[02])[\/.](0[1-9]|[12][0-9]|3[01])[\/.](18|19|20)[0-9]{2})|((0[469]|11)[\/.](0[1-9]|[12][0-9]|30)[\/.](18|19|20)[0-9]{2})|((02)[\/.](0[1-9]|1[0-9]|2[0-8])[\/.](18|19|20)[0-9]{2})|((02)[\/.]29[\/.](((18|19|20)(04|08|[2468][048]|[13579][26]))|2000))");
    return pattern.test(str);
}
function getAge(dateString) {
    var today = new Date();
    var birthDate = new Date(dateString);
    var age = today.getFullYear() - birthDate.getFullYear();
    var m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
        age--;
    }
    return age;
}

function lastnameip() {
    //debugger;
    document.getElementById("Lastname").removeAttribute('aria-describedby');
    document.getElementById("Lastname").setAttribute("aria-invalid", "false");
    var lname = $('input[name="Lastname"]').val();

    if (emptystring(lname) === true) {
        lname = "";
    }
    if (lname === "") {

        document.getElementById("divlname").style.display = 'block';
        document.getElementById("divLastNameValid").style.display = 'none';
        document.getElementById("Lastname").setAttribute('aria-describedby', "divlname");
        document.getElementById("Lastname").setAttribute("aria-invalid", "true");
    }
    // Check Name
    if (lname !== "" && (ContainAtoZSpecialchar(lname) === false || containsNumbers(lname) === true)) {


        document.getElementById("divLastNameValid").style.display = 'block';
        document.getElementById("divlname").style.display = 'none';
        document.getElementById("Lastname").setAttribute('aria-describedby', "divLastNameValid");
        document.getElementById("Lastname").setAttribute("aria-invalid", "true");
    }
    else if (lname !== "" && ContainAtoZSpecialchar(lname) === true) {

        document.getElementById("divlname").style.display = 'none';
        document.getElementById("divLastNameValid").style.display = 'none';

    }
    lname = lname.replace("' ", "'");
    lname = lname.replace("' ", "'");
    document.getElementById("Lastname").value = lname;

}

function firstnameip() {
    document.getElementById("Firstname").removeAttribute('aria-describedby');
    document.getElementById("Firstname").setAttribute("aria-invalid", "false");

    var fname = $('input[name="Firstname"]').val();

    if (emptystring(fname) === true) {
        fname = "";
    }
    if (fname === "") {

        document.getElementById("divfname").style.display = 'block';
        document.getElementById("divFirstNameValid").style.display = 'none';
        document.getElementById("Firstname").setAttribute('aria-describedby', "divfname");
        document.getElementById("Firstname").setAttribute("aria-invalid", "true");
    }

    if (fname !== "" && (ContainAtoZSpecialchar(fname) === false || containsNumbers(fname) === true)) {


        document.getElementById("divFirstNameValid").style.display = 'block';
        document.getElementById("divfname").style.display = 'none';
        document.getElementById("Firstname").setAttribute('aria-describedby', "divFirstNameValid");
        document.getElementById("Firstname").setAttribute("aria-invalid", "true");
    }
    else if (fname !== "" && ContainAtoZSpecialchar(fname) === true) {

        document.getElementById("divfname").style.display = 'none';
        document.getElementById("divFirstNameValid").style.display = 'none';

    }
    fname = fname.replace("' ", "'");
    fname = fname.replace("' ", "'");
    document.getElementById("Firstname").value = fname;
}
function DOBip() {
     //debugger;
    document.getElementById("dob").removeAttribute('aria-describedby');
    document.getElementById("dob").setAttribute("aria-invalid", "false");
    var Birthdate = $('input[name="DateOfBirth"]').val();
    if (Birthdate === "00/00/") {
        
        document.getElementById("divdob").style.display = 'block';
        document.getElementById("divdobValid").style.display = 'none';
        document.getElementById("dob").setAttribute('aria-describedby', "divdob");
        document.getElementById("dob").setAttribute("aria-invalid", "true");
    }
    if (Birthdate === "" || emptystring(Birthdate) === true) {
      
        document.getElementById("divdob").style.display = 'block';
        document.getElementById("divdobValid").style.display = 'none';
        document.getElementById("dob").setAttribute('aria-describedby', "divdob");
        document.getElementById("dob").setAttribute("aria-invalid", "true");
    }
    if (CheckDate(Birthdate) === false) {
     
        document.getElementById("divdobValid").style.display = 'block';
        document.getElementById("divdob").style.display = 'none';
        
        document.getElementById("dob").setAttribute('aria-describedby', "divdobValid");
        document.getElementById("dob").setAttribute("aria-invalid", "true");
    }
    else {
        document.getElementById("divdob").style.display = 'none';
        document.getElementById("divdobValid").style.display = 'none';
    }
    

}
function zipip() {
    //debugger;
    document.getElementById("Zipcode").removeAttribute('aria-describedby');
    document.getElementById("Zipcode").setAttribute("aria-invalid", "false");
    document.getElementById("Zipcode").setAttribute('aria-describedby', 'ResiAdd');

    var ResZipcode = $('input[name="Zipcode"]').val();
    if (emptystring(ResZipcode) === true) {
        ResZipcode = "";
    }
    document.getElementById("divreszipcode").style.display = 'none';
    document.getElementById("divreszipcodeReq").style.display = 'none';

    if (ResZipcode === "" && ResZipcode.trim().length === 0) {

        document.getElementById("divreszipcode").style.display = 'block';
        document.getElementById("divreszipcodeReq").style.display = 'none';
        document.getElementById("Zipcode").setAttribute('aria-describedby', "divreszipcode ResiAdd");
        document.getElementById("Zipcode").setAttribute("aria-invalid", "true");
    }
    if (ResZipcode !== "" && ResZipcode.length < "5") {

        document.getElementById("divreszipcodeReq").style.display = 'block';
        document.getElementById("divreszipcode").style.display = 'none';
        document.getElementById("Zipcode").setAttribute('aria-describedby', "divreszipcodeReq ResiAdd");
        document.getElementById("Zipcode").setAttribute("aria-invalid", "true");
    }
    if (ResZipcode !== "" && ResZipcode.length > "5") {

        document.getElementById("divreszipcodeReq").style.display = 'none';
        document.getElementById("divreszipcode").style.display = 'block';
        document.getElementById("Zipcode").setAttribute('aria-describedby', "divreszipcode ResiAdd");
        document.getElementById("Zipcode").setAttribute("aria-invalid", "true");
    }
    
}
function countyip() {
    //debugger;
    document.getElementById('btnCookieerror').style.display = 'block';
    document.getElementById("SelectedCountyId").removeAttribute('aria-describedby');
    document.getElementById("SelectedCountyId").setAttribute("aria-invalid", "false");
    document.getElementById("SelectedCountyId").setAttribute('aria-describedby', 'ResiAdd');

    var NYSCounty = $("#SelectedCountyId").find("option:selected").prop("value");
    document.getElementById("divrescounty").style.display = 'none';
    

    if (NYSCounty === "") {
        document.getElementById("divrescounty").style.display = 'block';
        document.getElementById("SelectedCountyId").setAttribute('aria-describedby', "divrescounty ResiAdd");
        document.getElementById("SelectedCountyId").setAttribute("aria-invalid", "true");
    }

   
};

function PersonalInfo() {
     
    lastnameip();
    firstnameip();
    countyip();
    zipip();
    DOBip();

}