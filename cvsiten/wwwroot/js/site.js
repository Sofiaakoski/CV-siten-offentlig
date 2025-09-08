namespace cvsiten.wwwroot.js
{
    


<div class="form-group">
    <label>Utbildningar:</label>
    <div id="educationFields">
        <input name="Education" class="form-control" />
    </div>
    <button type="button" id="addEducation" class="btn btn-secondary">Lägg till utbildning</button>
</div>

<div class="form-group">
    <label>Erfarenheter:</label>
    <div id="experienceFields">
        <input name="Experience" class="form-control" />
    </div>
    <button type="button" id="addExperience" class="btn btn-secondary">Lägg till erfarenhet</button>
</div>

<div class="form-group">
    <label>Kvalifikationer:</label>
    <div id="qualificationFields">
        <input name="Qualifications" class="form-control" />
    </div>
    <button type="button" id="addQualification" class="btn btn-secondary">Lägg till kvalifikation</button>
</div>

//<script>
//    document.getElementById("addEducation").addEventListener("click", function() {
//        var div = document.createElement("div");
//        var educationFields = document.getElementById("educationFields").children.length;
//        div.innerHTML = '<input name="Education" class="form-control mt-2" />';
//        document.getElementById("educationFields").appendChild(div);
//    });

//    document.getElementById("addExperience").addEventListener("click", function() {
//        var div = document.createElement("div");
//        var experienceFields = document.getElementById("experienceFields").children.length;
//        div.innerHTML = '<input name="Experience" class="form-control mt-2" />';
//        document.getElementById("experienceFields").appendChild(div);
//    });

//    document.getElementById("addQualification").addEventListener("click", function() {
//        var div = document.createElement("div");
//        var qualificationFields = document.getElementById("qualificationFields").children.length;
//        div.innerHTML = '<input name="Qualifications" class="form-control mt-2" />';
//        document.getElementById("qualificationFields").appendChild(div);
//    });
//</script>

<script>
document.getElementById("addEducation").addEventListener("click", function () {
    var educationFields = document.getElementById("educationFields");
    var index = educationFields.children.length; // Använd antal barn som index
    var div = document.createElement("div");
    div.innerHTML = `<input name="Education[${index}]" class="form-control mt-2" />`;
    educationFields.appendChild(div);
});

document.getElementById("addExperience").addEventListener("click", function () {
    var experienceFields = document.getElementById("experienceFields");
    var index = experienceFields.children.length;
    var div = document.createElement("div");
    div.innerHTML = `<input name="Experience[${index}]" class="form-control mt-2" />`;
    experienceFields.appendChild(div);
});

document.getElementById("addQualification").addEventListener("click", function () {
    var qualificationFields = document.getElementById("qualificationFields");
    var index = qualificationFields.children.length;
    var div = document.createElement("div");
    div.innerHTML = `<input name="Qualifications[${index}]" class="form-control mt-2" />`;
    qualificationFields.appendChild(div);
});

</script>
}