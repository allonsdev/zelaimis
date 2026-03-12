function colorProvinces(coveredProvinces) {
  const pastelBlue = "#AEC6CF";

  const allProvinces = document.querySelectorAll(".prov");

  allProvinces.forEach((province) => {
    const provinceId = province.getAttribute("id");

    if (coveredProvinces.includes(provinceId)) {
      province.style.fill = pastelBlue;
    } else {
      province.style.fill = "#FFFFFF";
    }
  });
}

function convertToDesiredFormat(name) {
  return "p_" + name.replace(/ /g, "_");
}

fetch("/GetData.aspx")
  .then((response) => response.json())
  .then((data) => {
    const provinceNames = data.map((item) => item.Name);

    const formattedProvinceNames = provinceNames.map(convertToDesiredFormat);

    colorProvinces(formattedProvinceNames);
    console.log(formattedProvinceNames);
  })
  .catch((error) => {
    console.error("Failed to fetch data: " + error);
  });

function provpoints(evt) {
  var tooltip = document.getElementById("tooltip");

  var targetElement = evt.target;

  tooltip.innerHTML = targetElement.id;

  var posX = evt.clientX;
  var posY = evt.clientY;

  tooltip.style.left = posX + "px";
  tooltip.style.top = posY + "px";
  tooltip.style.display = "block";
}

var svgProvince = document.getElementById("svg2799");

svgProvince.addEventListener("mousemove", provpoints);
