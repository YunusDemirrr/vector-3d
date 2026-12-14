using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Vector3D
{
    public sealed class StationGame : MonoBehaviour
    {
        public CoordinateDrone drone; public StationView view; public FeedbackAudio audioFeedback; public StationHUD hud;
        public enum Phase { Menu, Playing, Finished }
        public Phase State {get;private set;}
        MissionData[] missions;
        public int Index {get;private set;} public int Moves {get;private set;} public int Attempts {get;private set;}
        public int FirstTry {get;private set;} public int Hints {get;private set;}
        public int HintLevel {get;private set;} public bool GuidedMode {get;private set;}
        public bool PrePassed {get;private set;} public bool FinalPassed {get;private set;}
        public float Seconds {get;private set;} public Vector3Int StartCell {get;private set;} public Vector3Int Target {get;private set;}
        public MissionData Current => missions[Mathf.Clamp(Index,0,missions.Length-1)];
        public int Total => missions.Length; public bool IsPre => Index==0; public bool IsFinal => Index==Total-1;
        public string Message {get;private set;} public int MessageType {get;private set;}
        public bool Delivered {get;private set;} int missionAttempts;
        public bool HasLesson => !IsPre && !IsFinal;
        void Awake(){ missions=MissionData.Create(); State=Phase.Menu; GuidedMode=true; drone.ResetPosition(); view.ResetCamera(); view.ShowTarget(Vector3Int.zero,false); }
        public void ChooseMode(bool guided){if(State!=Phase.Playing)GuidedMode=guided;}
        public void Begin(){ Index=Moves=Attempts=FirstTry=Hints=0; PrePassed=FinalPassed=false; Seconds=0; State=Phase.Playing; drone.ResetPosition(); view.ResetCamera(); LoadMission(); }
        void LoadMission(){StartCell=drone.Cell; missionAttempts=HintLevel=0; Delivered=false; Target=StartCell+Current.Delta;
            view.ShowTarget(Target,GuidedMode && Index>=1 && Index<=2);
            SetMessage(IsPre?"Rotanı dene; ilk onay ön bilgi ölçümüdür.":IsFinal?"İlk onayda üç ekseni eşleştir. İpucu kapalı.":"Başlangıç + hareket = hedef. Üç ekseni ayrı hesapla.",0);
            if(HasLesson && GuidedMode) Speak(); }
        void SetMessage(string text,int type){Message=text;MessageType=type;}
        public void Speak(){if(State==Phase.Playing && HasLesson && !Delivered)audioFeedback.Narrate(Index);}
        public void Move(Vector3Int step){if(State!=Phase.Playing||Delivered)return;
            if(drone.Move(step)){Moves++; if(HintLevel==2)SetMessage("Kalan: "+Signed(Target-drone.Cell),0);}
            else SetMessage("Izgara dışı! X/Z: -4…4, Y: 0…4. Hareket miktarı hedef koordinat değildir.",2); }
        public void Hint(){if(State!=Phase.Playing||Delivered||IsPre||IsFinal)return;
            if(HintLevel==0)Hints++; HintLevel=Mathf.Min(2,HintLevel+1);
            if(HintLevel==1)SetMessage("Önce X: "+StartCell.x+" + ("+Current.Delta.x+"). Y ve Z için de aynı işlemi yap.",0);
            else {view.ShowTarget(Target,true);SetMessage("Kalan: "+Signed(Target-drone.Cell)+". İşaretçiyi izle.",0);} }
        public void Confirm(){if(State!=Phase.Playing)return; if(Delivered){Next();return;}
            Attempts++;missionAttempts++; Vector3Int d=Target-drone.Cell;
            if(d!=Vector3Int.zero){
                string reason=drone.Cell==Current.Delta && StartCell!=Vector3Int.zero?"Hareketi hedef sandın. Sabit başlangıca ekle.":AxisFeedback(d);
                SetMessage(reason+" Yeniden dene.",2);audioFeedback.Play(2);return;
            }
            if(missionAttempts==1){FirstTry++; if(IsPre)PrePassed=true; if(IsFinal)FinalPassed=true;}
            Delivered=true; view.ShowTarget(Target,true); SetMessage("Başarılı: üç eksen eşleşti. Sonraki görev için Space.",1);audioFeedback.Play(1); }
        string AxisFeedback(Vector3Int d){string t=""; if(d.x!=0)t+="X: "+(d.x>0?"+X (D)":"-X (A)")+". "; if(d.y!=0)t+="Y: "+(d.y>0?"yüksel (E)":"alçal (Q)")+". "; if(d.z!=0)t+="Z: "+(d.z>0?"+Z (W)":"-Z (S)")+". "; return t;}
        void Next(){Index++;if(Index>=Total){State=Phase.Finished;view.ShowTarget(Target,false);}else LoadMission();}
        public static string Format(Vector3Int v)=>$"({v.x}, {v.y}, {v.z})";
        static string Sign(int v)=>v>0?"+"+v:v.ToString();
        public static string Signed(Vector3Int v)=>$"X {Sign(v.x)} / Y {Sign(v.y)} / Z {Sign(v.z)}";
        void Update(){if(State==Phase.Playing)Seconds+=Time.deltaTime;
#if ENABLE_LEGACY_INPUT_MANAGER
            bool left=Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow),right=Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow),forward=Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow),back=Input.GetKeyDown(KeyCode.S)||Input.GetKeyDown(KeyCode.DownArrow),up=Input.GetKeyDown(KeyCode.E),down=Input.GetKeyDown(KeyCode.Q),enter=Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return),hint=Input.GetKeyDown(KeyCode.H),camera=Input.GetKeyDown(KeyCode.C),voice=Input.GetKeyDown(KeyCode.V),mute=Input.GetKeyDown(KeyCode.M),g=Input.GetKeyDown(KeyCode.G),b=Input.GetKeyDown(KeyCode.B);
#elif ENABLE_INPUT_SYSTEM
            var k=Keyboard.current;if(k==null)return;
            bool left=k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame,right=k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame,forward=k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame,back=k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame,up=k.eKey.wasPressedThisFrame,down=k.qKey.wasPressedThisFrame,enter=k.spaceKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame,hint=k.hKey.wasPressedThisFrame,camera=k.cKey.wasPressedThisFrame,voice=k.vKey.wasPressedThisFrame,mute=k.mKey.wasPressedThisFrame,g=k.gKey.wasPressedThisFrame,b=k.bKey.wasPressedThisFrame;
#else
            bool left=false,right=false,forward=false,back=false,up=false,down=false,enter=false,hint=false,camera=false,voice=false,mute=false,g=false,b=false;
#endif
            if(camera)view.CycleCamera();if(mute)audioFeedback.Muted=!audioFeedback.Muted;
            if(State!=Phase.Playing){if(g)ChooseMode(true);if(b)ChooseMode(false);if(enter)Begin();return;}
            if(left)Move(Vector3Int.left);else if(right)Move(Vector3Int.right);else if(forward)Move(new Vector3Int(0,0,1));else if(back)Move(new Vector3Int(0,0,-1));else if(up)Move(Vector3Int.up);else if(down)Move(Vector3Int.down);
            if(hint)Hint();if(voice)Speak();if(enter)Confirm(); }
    }
}
