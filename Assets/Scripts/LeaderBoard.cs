using System.Data;
using UnityEngine;

public class LeaderBoard : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public enum Typing
    {
        Rock = 0,
        Paper = 1,
        Scissors = 2,
        Inert = 3
    }
    public struct Player
    {
        public string name;
        public int id;
        public Typing type;
    }

    public Player[] teamRock;
    public Player[] teamPaper;
    public Player[] teamScissors;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
