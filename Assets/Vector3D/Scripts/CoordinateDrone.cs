using UnityEngine;

namespace Vector3D
{
    // The integer grid is the source of truth; the visible drone eases between cells.
    public sealed class CoordinateDrone : MonoBehaviour
    {
        public static readonly Vector3Int Minimum = new Vector3Int(-4,0,-4);
        public static readonly Vector3Int Maximum = new Vector3Int(4,4,4);
        public Vector3Int Cell { get; private set; }
        public Transform[] rotors;
        public static Vector3 World(Vector3Int cell) => new Vector3(cell.x*1.6f, .85f+cell.y*1.6f, cell.z*1.6f);
        public void ResetPosition() { Cell=Vector3Int.zero; transform.position=World(Cell); }
        public bool Move(Vector3Int delta)
        {
            Vector3Int next = Cell + delta;
            if(next.x<Minimum.x || next.y<Minimum.y || next.z<Minimum.z || next.x>Maximum.x || next.y>Maximum.y || next.z>Maximum.z) return false;
            Cell=next; return true;
        }
        void Update()
        {
            transform.position=Vector3.MoveTowards(transform.position, World(Cell), 12f*Time.deltaTime);
            if(rotors!=null) foreach(Transform rotor in rotors) if(rotor) rotor.Rotate(0, 900f*Time.deltaTime, 0, Space.Self);
        }
    }
}
