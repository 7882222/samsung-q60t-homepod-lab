(function(){
 var panel=null,row=0,state={tv:0,hp:50,tvmute:0,hpmute:0},busy=false;
 function api(path,done){var x=new XMLHttpRequest();x.open('GET','http://127.0.0.1:18765/'+path,true);x.timeout=2500;x.onload=function(){if(x.status===200){try{state=JSON.parse(x.responseText);}catch(e){}if(done)done();}};x.onerror=function(){if(panel)panel.lastChild.textContent='Нет соединения с передатчиком';};x.send();}
 function render(){if(!panel)return;var labels=['Телевизор: '+state.tv+' / 100','Звук телевизора: '+(state.tvmute?'выключен':'включён'),'HomePod: '+state.hp+' / 70','Звук HomePod: '+(state.hpmute?'выключен':'включён')];
  var items=panel.getElementsByClassName('sound-row');for(var i=0;i<4;i++){items[i].textContent=labels[i];items[i].style.background=i===row?'#245c8a':'#263342';items[i].style.border=i===row?'3px solid white':'3px solid transparent';}}
 function show(){if(panel)return;panel=document.createElement('div');panel.id='q60-sound-panel';panel.style.cssText='position:fixed;z-index:2147483647;left:22%;top:18%;width:56%;padding:32px;background:#142130;color:white;border-radius:24px;box-shadow:0 0 0 1000px rgba(0,0,0,.65);font:28px sans-serif;';
 var title=document.createElement('div');title.textContent='Звук · Телевизор и HomePod';title.style.cssText='font-size:34px;margin-bottom:24px;';panel.appendChild(title);
 for(var i=0;i<4;i++){var item=document.createElement('div');item.className='sound-row';item.style.cssText='padding:18px;margin:10px 0;border-radius:12px;';panel.appendChild(item);}
 var hint=document.createElement('div');hint.textContent='↑↓ выбрать · ←→ изменить · OK включить/выключить · Назад закрыть';hint.style.cssText='font-size:20px;margin-top:20px;';panel.appendChild(hint);document.body.appendChild(panel);row=0;api('state',render);render();}
 function close(){if(panel){panel.parentNode.removeChild(panel);panel=null;}}
 function change(d){var field=row===0?'tv':row===1?'tvmute':row===2?'hp':'hpmute',max=row===0?100:row===2?70:1;var value=row%2?1-state[field]:Math.max(0,Math.min(max,state[field]+d*2));state[field]=value;render();api('set?field='+field+'&value='+value);}
 window.Q60SoundPanel={open:show};
 setInterval(function(){var x=new XMLHttpRequest();x.open('GET','http://127.0.0.1:18765/panel',true);x.onload=function(){if(x.status===200&&x.responseText==='1')show();};x.send();},700);
 window.addEventListener('keydown',function(e){if(!panel)return;var k=e.keyCode;if(k===38||k===40){row=(row+(k===38?3:1))%4;render();}else if(k===37||k===39)change(k===37?-1:1);else if(k===13&&row%2)change(1);else if(k===10009||k===27)close();else if(k===447||k===448)return;else return;e.preventDefault();e.stopImmediatePropagation();},true);
 function requested(){try{var r=tizen.application.getCurrentApplication().getRequestedAppControl();if(!r)return;var data=r.appControl.data||[];for(var i=0;i<data.length;i++)if(data[i].key==='panel'&&data[i].value[0]==='sound'){show();return;}}catch(e){}}
 window.addEventListener('appcontrol',requested);document.addEventListener('visibilitychange',function(){if(!document.hidden)requested();});setTimeout(requested,500);
 setInterval(function(){if(panel)api('state',render);},1500);
}());
