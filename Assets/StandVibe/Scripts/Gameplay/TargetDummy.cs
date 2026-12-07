using UnityEngine;

namespace StandVibe.Gameplay
{
    public class TargetDummy : MonoBehaviour
    {
        public int points = 10;
        public void OnTagged()
        {
            Debug.Log("StandVibe: target tagged. +" + points + " points");
        }
    }
}
