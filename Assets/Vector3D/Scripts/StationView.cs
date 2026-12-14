using UnityEngine;
namespace Vector3D
{
    // The same world coordinate convention is used by the drone and all visual guides.
    public sealed class StationView : MonoBehaviour
    {
        public Camera stationCamera;
        public Transform marker;
        public LineRenderer[] projections;
        public Transform[] labels;
        public CoordinateDrone drone;
        int view;
        public void CycleCamera() { view=(view+1)%3; SetCamera(); }
        public void ResetCamera() { view=0; SetCamera(); }
        void SetCamera()
        {
            Vector3[] positions={new Vector3(14,13,-19),new Vector3(-15,13,-19),new Vector3(0,10,-24)};
            stationCamera.transform.position=positions[view]; stationCamera.transform.LookAt(new Vector3(0,2.6f,0));
            if(labels!=null) foreach(var label in labels) if(label) label.rotation=stationCamera.transform.rotation;
        }
        public void ShowTarget(Vector3Int target,bool visible)
        { marker.gameObject.SetActive(visible); marker.position=CoordinateDrone.World(target); }
        void LateUpdate()
        {
            Vector3 p=drone.transform.position;
            Vector3 ground=new Vector3(p.x,.09f,p.z);
            if(projections.Length>=3){
                SetLine(projections[0],new Vector3(0,.09f,0),new Vector3(p.x,.09f,0));
                SetLine(projections[1],new Vector3(p.x,.85f,p.z),p);
                SetLine(projections[2],new Vector3(p.x,.09f,0),ground);
            }
            if(marker.gameObject.activeSelf) marker.Rotate(0,25*Time.deltaTime,0);
        }
        static void SetLine(LineRenderer line,Vector3 a,Vector3 b) {line.SetPosition(0,a);line.SetPosition(1,b);}
    }
}
