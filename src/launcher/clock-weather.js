(function () {
 function update() {
  var clock=document.getElementById('clock');
  if(!clock || typeof Data==='undefined')return;
  var line=document.getElementById('clock-weather');
  if(!line){line=document.createElement('div');line.id='clock-weather';line.style.cssText='font-size:66px;line-height:1.5;margin-top:10px;max-width:650px;color:#e6edf5;';clock.appendChild(line);}
  var w=Data.weather;if(!w){line.textContent='';return;}
  var code=w.code,icon=code===0?'☀':code<=3?'☁':code<=48?'☁':code<=67?'☂':code<=77?'❄':code<=82?'☂':'ϟ';
  line.textContent=icon+'  '+Data.degrees(w.temp);

 }
 setInterval(update,5000);update();
}());
