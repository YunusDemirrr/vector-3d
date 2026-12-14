using UnityEngine;
namespace Vector3D
{
    // Resolution-independent immediate-mode HUD; no external fonts or packages.
    public sealed class StationHUD : MonoBehaviour
    {
        public StationGame game;
        static readonly Color ink=new Color32(8,16,30,255), panel=new Color32(15,29,48,255), muted=new Color32(159,183,204,255), white=new Color32(238,247,255,255), cyan=new Color32(78,226,237,255), amber=new Color32(255,193,91,255), green=new Color32(106,240,168,255);
        GUIStyle small, body, big, heading, button, center; Texture2D pixel;
        void Init(){if(pixel)return;pixel=Texture2D.whiteTexture;
            small=Style(18,muted);body=Style(23,white);big=Style(44,white,true);heading=Style(27,cyan,true);center=Style(23,white,true);center.alignment=TextAnchor.MiddleCenter;
            button=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold,wordWrap=true};button.normal.textColor=white;button.hover.textColor=cyan;button.active.textColor=cyan;}
        GUIStyle Style(int size,Color color,bool bold=false){var s=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,wordWrap=true,alignment=TextAnchor.UpperLeft};s.normal.textColor=color;return s;}
        void Fill(float x,float y,float w,float h,Color c){Color old=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),pixel);GUI.color=old;}
        void L(float x,float y,float w,float h,string text,GUIStyle style){GUI.Label(new Rect(x,y,w,h),text,style);}
        bool B(float x,float y,float w,float h,string text,bool selected=false){
            bool result=GUI.Button(new Rect(x,y,w,h),text,button);
            if(selected){
                // A persistent outline plus a text label: not dependent on a checkmark glyph or color alone.
                Fill(x,y,w,3,cyan);Fill(x,y+h-3,w,3,cyan);
                Fill(x,y,3,h,cyan);Fill(x+w-3,y,3,h,cyan);
            }
            if(result)GUIUtility.keyboardControl=0;return result;
        }
        void OnGUI(){if(!game)return;Init();Matrix4x4 old=GUI.matrix;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1600f,Screen.height/900f,1));
            Fill(0,0,1600,117,ink);Fill(0,783,1600,117,ink);Fill(0,117,370,666,panel);Fill(1230,117,370,666,panel);
            Fill(0,113,1600,3,cyan);Fill(0,783,1600,3,cyan);
            L(30,18,600,60,"VECTOR 3D  /  UZAY İSTASYONU",heading);L(30,57,650,34,"UZAMSAL KOORDİNAT EĞİTİM SİMÜLATÖRÜ  |  WEB v1.2",small);
            if(B(1280,22,140,57,game.audioFeedback.Muted?"Ses kapalı [M]":"Ses açık [M]"))game.audioFeedback.Muted=!game.audioFeedback.Muted;
            if(B(1430,22,140,57,"Kamera [C]"))game.view.CycleCamera();
            L(30,805,1540,78,"A / D  X ekseni     |     Q / E  Y yüksekliği     |     S / W  Z derinliği     |     SPACE  Onay / ilerle     |     H  İpucu     |     C  Kamera     |     V  Sesli anlatım",body);
            if(game.State==StationGame.Phase.Menu){Overlay(false);GUI.matrix=old;return;}
            if(game.State==StationGame.Phase.Finished){Overlay(true);GUI.matrix=old;return;}
            Left(); Right(); GUI.matrix=old;
        }
        void Left(){var m=game.Current;
            L(30,135,310,28,$"GÖREV {game.Index+1:00} / {game.Total:00}",small);
            for(int i=0;i<game.Total;i++)Fill(30+i*52,169,45,7,i<game.Index||i==game.Index&&game.Delivered?green:i==game.Index?cyan:ink);
            L(30,185,310,41,m.Name,heading);
            L(30,228,310,28,"SABİT BAŞLANGIÇ (X,Y,Z)",small);L(30,253,310,53,StationGame.Format(game.StartCell),big);
            L(30,307,310,27,"İSTENEN YER DEĞİŞTİRME",small);
            RelativeAxis(30,"X",m.Delta.x,new Color32(255,111,122,255),"+X / sağ","-X / sol");
            RelativeAxis(136,"Y",m.Delta.y,green,"Yukarı","Aşağı");
            RelativeAxis(242,"Z",m.Delta.z,new Color32(102,159,255,255),"+Z / ileri","-Z / geri");
            L(30,433,310,81,m.Brief,Style(19,white));
            if(game.HasLesson){L(30,517,310,28,"KONU / SES DÖKÜMÜ",small);L(30,546,310,106,m.Lesson,Style(19,white));
                if(B(30,654,310,45,"Anlatımı dinle [V]"))game.Speak();
                if(B(30,705,310,53,game.HintLevel==0?"İpucu 1 [H]":game.HintLevel==1?"İpucu 2 [H]":"İpucu açık [H]"))game.Hint();
            }else L(30,550,310,125,game.IsFinal?"Başarı ölçütü: ilk onayda üç eksen doğru. İşaretçi ve ipucu kapalı; hatadan sonra yeniden dene.":"Bu ilk görevde ipucu yok. İlk onayın ardından geri bildirimle tekrar deneyebilirsin.",body);
        }
        void RelativeAxis(float x,string axis,int value,Color color,string positive,string negative){
            L(x,335,100,24,axis+" ekseni",Style(18,color,true));L(x,358,100,43,value>0?"+"+value:value.ToString(),Style(34,color,true));
            L(x,400,100,27,value>0?positive:value<0?negative:"Sabit",small);
        }
        void Right(){L(1254,140,322,30,"DRONE TELEMETRİSİ",small);L(1254,177,322,65,StationGame.Format(game.drone.Cell),big);
            Axis(1254,248,"X   /   YATAY",new Color32(255,111,122,255),Vector3Int.left,Vector3Int.right,"-X Sol [A]","+X Sağ [D]");
            Axis(1254,333,"Y   /   YÜKSEKLİK",green,Vector3Int.down,Vector3Int.up,"-Y Alçal [Q]","+Y Yüksel [E]");
            Axis(1254,418,"Z   /   DERİNLİK",new Color32(102,159,255,255),new Vector3Int(0,0,-1),new Vector3Int(0,0,1),"-Z Geri [S]","+Z İleri [W]");
            if(B(1254,513,322,62,game.Delivered?"SONRAKİ GÖREV >":"TESLİMATI ONAYLA"))game.Confirm();
            Color c=game.MessageType==1?green:game.MessageType==2?amber:cyan;Fill(1254,590,4,116,c);var msg=Style(19,c);L(1267,590,309,116,game.Message,msg);
            L(1254,722,322,27,$"Adım: {game.Moves}    Onay: {game.Attempts}    İpucu: {game.Hints}",small);
        }
        void Axis(float x,float y,string name,Color color,Vector3Int a,Vector3Int b,string na,string nb){Fill(x,y+6,6,24,color);L(x+14,y,310,32,name,small);int oldSize=button.fontSize;button.fontSize=17;
            if(B(x,y+35,155,43,na))game.Move(a);if(B(x+165,y+35,157,43,nb))game.Move(b);button.fontSize=oldSize;}
        void Overlay(bool finished){Fill(375,130,850,637,new Color32(8,18,32,250));Fill(375,130,850,4,cyan);
            if(!finished){L(424,168,750,36,"GÖREV KONTROL / BRİFİNG",heading);L(424,218,750,62,"Rotayı hesapla, kargoyu ulaştır.",Style(35,white,true));
                L(424,290,750,100,"Altı sevkiyatta başlangıç konumuna verilen hareketi ekle ve drone'u hedefe götür. İlk görev ön bilgi, son görev bağımsız değerlendirmedir.",body);
                L(424,395,750,85,"Her tuş bir birim hareket. X yatay (A/D), Y yükseklik (Q/E), Z derinlik (S/W). Fareyle de oynayabilirsin. Süre sınırı yok.",body);
                L(424,490,750,45,"Desteğini seç: rehberli (işaretçi + anlatım) veya bağımsız (isteğe bağlı ipucu).",small);
                if(B(424,545,365,60,game.GuidedMode?"Rehberli [G] - SEÇİLİ":"Rehberli [G]",game.GuidedMode))game.ChooseMode(true);
                if(B(809,545,365,60,!game.GuidedMode?"Bağımsız [B] - SEÇİLİ":"Bağımsız [B]",!game.GuidedMode))game.ChooseMode(false);
                L(424,606,750,28,game.GuidedMode?"SEÇİLİ MOD: REHBERLİ":"SEÇİLİ MOD: BAĞIMSIZ",Style(19,cyan,true));
                if(B(424,645,750,65,"EĞİTİME BAŞLA [SPACE]"))game.Begin();
            }else{L(424,168,750,36,"GÖREV KONTROL / SONUÇ",heading);L(424,222,750,65,"Tüm sevkiyatlar tamamlandı.",Style(37,white,true));
                L(424,302,750,80,"Ön bilgi, ilk onay: "+(game.PrePassed?"doğru":"yeniden denedi")+"\nFinal, ilk onay: "+(game.FinalPassed?"başarı ölçütü karşılandı":"başarı ölçütü karşılanmadı"),body);
                L(424,390,750,82,$"İlk onayda doğru: {game.FirstTry}/{game.Total}  |  İpucu kullanılan görev: {game.Hints}\nAdım: {game.Moves}  |  Onay: {game.Attempts}  |  Süre: {Mathf.RoundToInt(game.Seconds)} sn",body);
                L(424,485,750,90,"Hedef konum, başlangıca her eksendeki hareketin eklenmesiyle bulunur. İlk onay başarısı bir performans göstergesidir; tek başına öğrenme artışını kanıtlamaz.",body);
                if(B(424,635,750,75,"YENİDEN OYNA [SPACE]"))game.Begin();
            }
        }
    }
}
