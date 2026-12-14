using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vector3D;

namespace Vector3DEditor
{
    // Creates a genuine editable Unity scene, with persistent materials and mesh primitives.
    public static class StationSceneBuilder
    {
        const string Root="Assets/Vector3D", ScenePath=Root+"/Scenes/VectorStation.unity";
        static Material navy, steel, dark, cyan, red, green, blue, white, yellow;
        static List<Transform> labels;
        [MenuItem("VECTOR 3D/01 - Uzay istasyonu sahnesini oluştur")]
        public static void Build()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            // Register physical folders synchronously before any asset is created.
            if (!EnsureOutputFolders()) return;
            navy=Mat("01_Navy",new Color(.035f,.085f,.14f));steel=Mat("02_Steel",new Color(.21f,.32f,.42f));dark=Mat("03_Graphite",new Color(.07f,.11f,.16f));
            cyan=Mat("04_Cyan",new Color(.12f,.87f,.95f),true);red=Mat("05_X_Red",new Color(1,.18f,.23f),true);green=Mat("06_Y_Green",new Color(.15f,1,.46f),true);blue=Mat("07_Z_Blue",new Color(.22f,.45f,1),true);
            white=Mat("08_Ice",new Color(.78f,.89f,.95f));yellow=Mat("09_Amber",new Color(1,.61f,.13f),true);labels=new List<Transform>();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var environment=Group("01 | STATION ENVIRONMENT"); var grid=Group("02 | COORDINATE GRID");var player=Group("03 | CARGO DRONE");var guides=Group("04 | NAVIGATION GUIDES");var systems=Group("05 | GAME SYSTEMS");
            Box("Platform",environment,new Vector3(0,-.28f,0),new Vector3(15.5f,.55f,15.5f),navy);
            for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++){
                Box($"Deck tile {x},{z}",grid,new Vector3(x*1.6f,-.025f,z*1.6f),new Vector3(1.53f,.055f,1.53f),(x+z)%2==0?dark:navy);
                Box("Grid node",grid,new Vector3(x*1.6f,.025f,z*1.6f),new Vector3(.115f,.04f,.115f),steel);
            }
            for(int i=-4;i<=4;i++){
                Box("X tick",grid,new Vector3(i*1.6f,.07f,0),new Vector3(.08f,.045f,.40f),red);
                Box("Z tick",grid,new Vector3(0,.075f,i*1.6f),new Vector3(.40f,.045f,.08f),blue);
                if(i!=0){Label(i.ToString(),grid,new Vector3(i*1.6f,.28f,-.49f),.13f,new Color(1,.45f,.48f));Label(i.ToString(),grid,new Vector3(-.55f,.28f,i*1.6f),.13f,new Color(.45f,.65f,1));}
            }
            Box("X axis",grid,new Vector3(0,.055f,0),new Vector3(14.1f,.06f,.075f),red);
            Box("Z axis",grid,new Vector3(0,.06f,0),new Vector3(.075f,.06f,14.1f),blue);
            // Y scale is offset from the central flight path, with tick marks at identical heights.
            Box("Y ruler",grid,new Vector3(-7.1f,3.9f,-7.1f),new Vector3(.12f,7.8f,.12f),green);
            for(int y=0;y<=4;y++){float h=.85f+y*1.6f;Box("Height tick",grid,new Vector3(-7.1f,h,-7.1f),new Vector3(.55f,.08f,.12f),green);Label("Y "+y,grid,new Vector3(-7.1f,h,-7.6f),.20f,new Color(.4f,1,.65f));}
            Label("+X",grid,new Vector3(7.1f,.7f,0),.26f,Color.red);Label("−X",grid,new Vector3(-7.1f,.7f,0),.26f,Color.red);
            Label("+Z",grid,new Vector3(0,.7f,7.1f),.26f,new Color(.4f,.65f,1));Label("−Z",grid,new Vector3(0,.7f,-7.1f),.26f,new Color(.4f,.65f,1));Label("0",grid,new Vector3(-.38f,.25f,-.38f),.17f,Color.white);
            // Architectural trim sits outside the reachable grid; no collision traps.
            for(int side=-1;side<=1;side+=2){
                Box("Edge rail X",environment,new Vector3(0,.16f,side*7.55f),new Vector3(15.6f,.3f,.26f),steel);
                Box("Edge rail Z",environment,new Vector3(side*7.55f,.16f,0),new Vector3(.26f,.3f,15.6f),steel);
                Box("Light strip X",environment,new Vector3(0,.335f,side*7.55f),new Vector3(15.2f,.055f,.075f),cyan);
                Box("Light strip Z",environment,new Vector3(side*7.55f,.335f,0),new Vector3(.075f,.055f,15.2f),cyan);
            }
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2){
                Vector3 p=new Vector3(x*8.1f,0,z*8.1f);Box("Structural pylon",environment,p+Vector3.up*1.5f,new Vector3(.72f,3,.72f),steel);
                Box("Pylon status",environment,p+Vector3.up*3.03f,new Vector3(.78f,.15f,.78f),yellow);
                Box("Pylon base",environment,p+Vector3.up*.1f,new Vector3(1.3f,.2f,1.3f),dark);
            }
            for(int i=0;i<5;i++){float x=-5.6f+i*2.8f;Box("Cargo container",environment,new Vector3(x,.55f,8.15f),new Vector3(1.7f,1.1f,.7f),steel);Box("Cargo band",environment,new Vector3(x,.55f,7.77f),new Vector3(1.45f,.16f,.06f),i%2==0?yellow:cyan);}
            // Drone model: independent fuselage, payload, skids and animated rotors.
            var drone=player.gameObject.AddComponent<CoordinateDrone>();player.position=CoordinateDrone.World(Vector3Int.zero);
            Box("Fuselage",player,Vector3.zero,new Vector3(.78f,.31f,.95f),white);Box("Core",player,new Vector3(0,.21f,0),new Vector3(.48f,.15f,.51f),cyan);
            Box("Cargo pod",player,new Vector3(0,-.28f,0),new Vector3(.50f,.25f,.51f),yellow);Box("Forward optic",player,new Vector3(0,.02f,.49f),new Vector3(.33f,.14f,.06f),cyan);
            var rotors=new List<Transform>();
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2){
                Vector3 p=new Vector3(x*.66f,.06f,z*.60f);var arm=Box("Drone arm",player,p*.5f,new Vector3(.83f,.10f,.12f),steel);arm.localRotation=Quaternion.Euler(0,-x*z*42,0);
                Cylinder("Motor",player,p,new Vector3(.22f,.09f,.22f),dark);var rotor=Group("Rotor",player);rotor.localPosition=p+Vector3.up*.12f;
                Box("Blade",rotor,Vector3.zero,new Vector3(.50f,.035f,.085f),white);Box("Blade",rotor,Vector3.zero,new Vector3(.085f,.035f,.50f),white);rotors.Add(rotor);
            }drone.rotors=rotors.ToArray();
            var marker=Group("Holographic delivery marker",guides);
            for(int i=0;i<16;i++){float a=i*Mathf.PI*2/16;var seg=Box("Ring segment",marker,new Vector3(Mathf.Cos(a)*.89f,-.38f,Mathf.Sin(a)*.89f),new Vector3(.31f,.075f,.075f),cyan);seg.localRotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg-90,0);}
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)Box("Hologram corner",marker,new Vector3(x*.73f,.10f,z*.73f),new Vector3(.075f,.82f,.075f),cyan);
            marker.gameObject.SetActive(false);
            var projection=new[]{Line("X projection",guides,red),Line("Y projection",guides,green),Line("Z projection",guides,blue)};
            var cameraGo=new GameObject("Station Camera",typeof(Camera),typeof(AudioListener));var camera=cameraGo.GetComponent<Camera>();cameraGo.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=11.9f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.035f,.07f,.12f);camera.rect=new Rect(.23125f,.13f,.5375f,.74f);camera.nearClipPlane=.1f;camera.farClipPlane=150;camera.transform.position=new Vector3(14,13,-19);camera.transform.LookAt(new Vector3(0,2.6f,0));
            foreach(var label in labels) label.rotation=camera.transform.rotation;
            Light("Key light",new Vector3(50,-35,0),new Color(.82f,.91f,1),1.45f);Light("Fill light",new Vector3(32,145,0),new Color(.36f,.65f,1),.7f);RenderSettings.ambientLight=new Color(.45f,.51f,.60f);
            var view=systems.gameObject.AddComponent<StationView>();view.stationCamera=camera;view.marker=marker;view.projections=projection;view.labels=labels.ToArray();view.drone=drone;
            var audio=systems.gameObject.AddComponent<FeedbackAudio>();audio.lessons=new AudioClip[6];for(int i=1;i<=4;i++)audio.lessons[i]=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/lesson"+i+".wav");audio.success=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/success.wav");audio.error=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/error.wav");var game=systems.gameObject.AddComponent<StationGame>();var hud=systems.gameObject.AddComponent<StationHUD>();game.drone=drone;game.view=view;game.audioFeedback=audio;game.hud=hud;hud.game=game;
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene,ScenePath)){Debug.LogError("VECTOR 3D: Sahne kaydedilemedi: "+ScenePath);return;}EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};AssetDatabase.SaveAssets();Selection.activeGameObject=systems.gameObject;Debug.Log("VECTOR 3D hazır. Play ile başlatın. Sahne: "+ScenePath);
        }
        static bool EnsureOutputFolders()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(string name in new[]{"Materials","Scenes"}){
                string path=Root+"/"+name;
                if(!AssetDatabase.IsValidFolder(path))AssetDatabase.CreateFolder(Root,name);
                if(!AssetDatabase.IsValidFolder(path)){Debug.LogError("Klasör oluşturulamadı: "+path);return false;}
            }
            return true;
        }
        static Material Mat(string name,Color color,bool emit=false){string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s || UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline==null)s=Shader.Find("Standard");m=new Material(s);m.color=color;if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",emit?0:.24f);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.36f);if(emit&&m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.65f);}AssetDatabase.CreateAsset(m,path);return m;}
        static Transform Group(string name,Transform parent=null){var t=new GameObject(name).transform;if(parent)t.SetParent(parent,false);return t;}
        static Transform Primitive(PrimitiveType kind,string name,Transform parent,Vector3 p,Vector3 scale,Material m){var g=GameObject.CreatePrimitive(kind);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());return g.transform;}
        static Transform Box(string n,Transform p,Vector3 v,Vector3 s,Material m)=>Primitive(PrimitiveType.Cube,n,p,v,s,m);
        static Transform Cylinder(string n,Transform p,Vector3 v,Vector3 s,Material m)=>Primitive(PrimitiveType.Cylinder,n,p,v,s,m);
        static void Label(string text,Transform p,Vector3 pos,float size,Color color){var t=Group("Label "+text,p);t.localPosition=pos;var mesh=t.gameObject.AddComponent<TextMesh>();mesh.text=text;mesh.fontSize=48;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.color=color;Font font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(font){mesh.font=font;t.GetComponent<MeshRenderer>().sharedMaterial=font.material;}labels.Add(t);}
        static LineRenderer Line(string n,Transform p,Material m){var t=Group(n,p);var l=t.gameObject.AddComponent<LineRenderer>();l.sharedMaterial=m;l.positionCount=2;l.startWidth=l.endWidth=.075f;l.useWorldSpace=true;l.SetPosition(0,Vector3.zero);l.SetPosition(1,Vector3.zero);return l;}
        static void Light(string n,Vector3 r,Color color,float intensity){var g=new GameObject(n,typeof(Light));g.transform.rotation=Quaternion.Euler(r);var l=g.GetComponent<Light>();l.type=LightType.Directional;l.color=color;l.intensity=intensity;l.shadows=LightShadows.None;}
    }
}
