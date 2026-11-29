using BepInEx;
using GorillaNetworking;
using UnityEngine;
using TMPro;

namespace Joincode
{
    [BepInPlugin("biggycheese.joincodemod", "Join Code", "1.0.0")]
    public class JoinCodeMod : BaseUnityPlugin
    {
        public string roomCode = "";
        private TextMeshPro headsetText;
        private bool showtext = true;
        private void OnGUI()
        {
            roomCode = GUILayout.TextField(roomCode, GUILayout.Width(200));
            if (GUILayout.Button("Join", GUILayout.Width(200)))
            {
                PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(roomCode, JoinType.Solo);
            }
            if (GUILayout.Button("Disconnect", GUILayout.Width(200)))
            {
                NetworkSystem.Instance.ReturnToSinglePlayer();
            }
            if (NetworkSystem.Instance.InRoom)
            {
                GUILayout.Label("Current Code : " + NetworkSystem.Instance.RoomName);
            }
            else
            {
                GUILayout.Label("Waiting for room code...");
            }
            showtext = (GUILayout.Toggle(showtext, "Headset Text", GUILayout.Width(200)));
        }
        private void Update()
        {
            if (Camera.main == null) return; // no head camera yet yk
            if (headsetText == null)
            {
                headsetText = new GameObject("HeadsetText").AddComponent<TextMeshPro>();
                headsetText.fontSize = 0.4f;
                headsetText.alignment = TextAlignmentOptions.Center;
            }
            Transform head = Camera.main.transform;
            headsetText.transform.position = head.TransformPoint(new Vector3(-0.3f, 0.4f, 0.5f));
            headsetText.transform.rotation = head.rotation;
            headsetText.text = "Waiting for room code...";
            headsetText.gameObject.SetActive(showtext);
            if (NetworkSystem.Instance.InRoom)
            {
                headsetText.text = "Current Code : " + NetworkSystem.Instance.RoomName;
            }
            else
            {
                headsetText.text = "Waiting for room code...";
            }
        }
    }
}