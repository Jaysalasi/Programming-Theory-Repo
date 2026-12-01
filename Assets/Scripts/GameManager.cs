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
        float virtualWidth = Screen.width / scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        GUI.skin.label.fontSize = 14;
        GUI.skin.label.wordWrap = true;
        GUI.skin.button.fontSize = 14;
        GUI.skin.box.fontSize = 15;

        DrawControlPanel();
        DrawStatusPanel(virtualWidth);

    }

    private void DrawControlPanel()
    {
        if (DataManager.Instance != null )
        {      
            GUI.Box(new Rect(10, 10, 330, 500), "Yo " + DataManager.Instance.playerName + "!" );
        }

            float y = 42f;
            
            GUI.Label(new Rect(20, 40, 330, 500), "Robot Rescue Arena" );
            y += 12f;

            GUI.Label(new Rect(20, y, 310, 22), "1. Choose a Robot");
            y += 24f;

            for (int i = 0; i < robots.Count; i++)
            {
                Color old = GUI.backgroundColor;
                if (i == selectedRobot) GUI.backgroundColor = Color.yellow;

                string label = robots[i].RobotType + " (energy " + Mathf.RoundToInt(robots[i].Energy) + ")";
                if (GUI.Button(new Rect(20, y, 310, 30), label)) selectedRobot = i;

                GUI.backgroundColor = old;
                y += 34f;
            }

            y += 6f;
            GUI.Label(new Rect(20, y, 310, 22), "2. Choose a survivor");
            y += 24f;

            for (int i = 0; i < survivors.Count; i++)
            {
                Color old = GUI.backgroundColor;
                if (i == selectedSurvivor) GUI.backgroundColor = Color.yellow;
                if (GUI.Button(new Rect(20, y, 310, 30), survivors[i].name)) selectedSurvivor = i;
                GUI.backgroundColor = old;
                y+= 34f;
            }

            RescueRobot robot = robots[selectedRobot];

            y += 6f;
            GUI.Label(new Rect(20, y, 310, 22), "3. Give a task");
            y += 24f;

            // Same two calls for ANY robot type. Each robot answers in its way;
            if (GUI.Button(new Rect(20, y, 310, 36), "Move to survivor"))
            {
                robot.MoveToTarget(survivors[selectedSurvivor]);
            }

            y += 46f;

            if (GUI.Button(new Rect(20, y, 310, 36), "Rescue (use robot's specialty)"))
            {
                robot.Rescue();
            }

            y += 46f;

            GUI.Label(new Rect(20, y, 310, 70), robot.StatusMessage);

    }

    private void DrawStatusPanel(float virtualWidth)
    {
        float panelWidth = 300f;
        float x = virtualWidth - panelWidth - 10f;

        GUI.Box(new Rect(x, 10, panelWidth, 120f + survivors.Count * 100f), "STATUS");
        float y = 42f;

        RescueRobot robot = robots[selectedRobot];
        GUI.Label(new Rect(x + 10, y, panelWidth - 20, 22), "Selected " + robot.RobotType);
        y += 24f;

        GUI.Label(new Rect(x+10, y, 70, 20), "Energy");
        DrawBar(new Rect(x+80, y+3, panelWidth - 95, 14), robot.Energy / robot.MaxEnergy, new Color(0.2f, 0.8f, 1f));

        foreach (Survivor s in survivors)
        {
            string tag = s.IsRescued ? " - RESCUED" : (s.IsLost ? " - LOST" : "");
            GUI.Label( new Rect(x + 10, y, panelWidth - 20, 22), s.name + tag);
            y += 24f;

            GUI.Label(new Rect(x + 10, y, 70, 20), "Health");
            DrawBar(new Rect(x + 80, y + 3, panelWidth - 95, 14), s.Health / Survivor.MaxHealth, new Color(0.9f, 0.2f, 0.2f));
            y += 22f;

            GUI.Label(new Rect(x + 10, y, 70, 20), "Rescue");
            DrawBar(new Rect(x + 80, y + 3, panelWidth - 95, 14), s.RescueProgress / Survivor.MaxProgress, new Color(0.3f, 0.9f, 0.4f));
            y += 40f;
        }
    }

    private static void DrawBar(Rect rect, float fill, Color color)
    {
        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = color;
        GUI.DrawTexture( new Rect(rect.x + 2, rect.y + 2, (rect.width - 4) * Mathf.Clamp01(fill), rect.height - 4), Texture2D.whiteTexture);
        GUI.color = old;
    }

}
