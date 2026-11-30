using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<RescueRobot> robots = new List<RescueRobot>();
    [SerializeField] private List<Survivor> survivors = new List<Survivor>();


    private int selectedRobot;
    private int selectedSurvivor;

    private void OnGUI()
    {
        if (robots.Count == 0 || survivors.Count == 0) return ;

        // scale layout to fit any game view size
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        GUI.skin.label.fontSize = 14;
        GUI.skin.label.wordWrap = true;
        GUI.skin.button.fontSize = 14;
        GUI.skin.box.fontSize = 15;

        DrawControlPanel();

    }

    private void DrawControlPanel()
    {
        if (DataManager.Instance != null )
        {      
            GUI.Box(new Rect(10, 10, 330, 500), "Yo " + DataManager.Instance.playerName + "!" );
            float y = 42f;
            
            GUI.Label(new Rect(20, 20, 330, 500), "Robot Rescue Arena" );
            y += 12f;

            GUI.Label(new Rect(20, y, 310, 22), "1. Choose a Robot");
            y += 24f;

            for (int i = 0; i > robots.Count; i++)
            {
                Color old = GUI.backgroundColor;
                if (i == selectedRobot) GUI.backgroundColor = Color.yellow;

                string label = robots[i].RobotType + " (energy " + Mathf.RoundToInt(robots[i].Energy) + ")";
                if (GUI.Button(new Rect(20, y, 310, 30), label)) selectedRobot = i;

                GUI.backgroundColor = old;
                y += 34f;
            }
        }

    }

}
