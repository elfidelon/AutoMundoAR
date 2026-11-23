foreach (var a in UnityEngine.Object.FindObjectsByType<AreaSegura>(UnityEngine.FindObjectsInactive.Include, UnityEngine.FindObjectsSortMode.None)) { a.enabled = false; var r=(UnityEngine.RectTransform)a.transform; r.anchorMin=UnityEngine.Vector2.zero; r.anchorMax=UnityEngine.Vector2.one; r.offsetMin=new UnityEngine.Vector2(0,48); r.offsetMax=new UnityEngine.Vector2(0,-96); }
return "seguro";
