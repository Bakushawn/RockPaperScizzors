using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBehavior : MonoBehaviour
{
    public enum Typing
    {
        Rock = 0,
        Paper = 1,
        Scissors = 2,
        Inert = 3
    }
    public enum Outcome
    {
        Win = 1,
        Lose = -1,
        Tie = 0
    }
    
    public float moveSpeed = 3f;
    public Typing type = Typing.Inert;
    public string playerName = "kevin";
    public Sprite[] Sprites;
    public int ID;

    private SpriteRenderer spriteRenderer;


    private Rigidbody2D rigidBody;
    private Vector2 lastVelocity;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        TMP_Text nameLabel = GetComponentInChildren<TMP_Text>();

        nameLabel.text = playerName;


        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        type = (Typing)UnityEngine.Random.Range(0, 3);

        ChangeSprite((int)type);

        rigidBody = GetComponent<Rigidbody2D>();
        SetRandomVelocity();
        
    }

    // Update is called once per frame
    void Update()
    {
        lastVelocity = rigidBody.linearVelocity;
    }

    void SetRandomVelocity()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        rigidBody.linearVelocity = randomDirection * moveSpeed;
        rigidBody.angularVelocity += 100f;
    }

    public Typing getTyping()
    {
        return type;
    }


    private Outcome playRPS(Typing opponent)
    {
        switch (type)
        {
            case Typing.Rock:
                switch (opponent)
                {
                    case Typing.Rock:
                        return Outcome.Tie;
                    case Typing.Paper:
                        return Outcome.Lose;
                    case Typing.Scissors:
                        return Outcome.Win;
                    default:
                        return Outcome.Tie;
                }
            // break;
            case Typing.Paper:
                switch (opponent)
                {
                    case Typing.Rock:
                        return Outcome.Win;
                    case Typing.Paper:
                        return Outcome.Tie;
                    case Typing.Scissors:
                        return Outcome.Lose;
                    default:
                        return Outcome.Tie;
                }
            // break;
            case Typing.Scissors:
                switch (opponent)
                {
                    case Typing.Rock:
                        return Outcome.Lose;
                    case Typing.Paper:
                        return Outcome.Win;
                    case Typing.Scissors:
                        return Outcome.Tie;
                    default:
                        return Outcome.Tie;
                }
            // break;
            default:
                return Outcome.Tie;
                // break;
        }
        //return Outcome.Tie;
    }

    private void ChangeSprite(int index)
    {
        if (index >= 0 && index < Sprites.Length)
        {
            spriteRenderer.sprite = Sprites[index];
        }
    }
    private void ChangeSprite(Typing index)
    {
            spriteRenderer.sprite = Sprites[(int)index];
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 collisionNormal = collision.contacts[0].normal;

        if (collision.gameObject.TryGetComponent<PlayerBehavior>(out var collided))
        {
            if (playRPS(collided.getTyping()) == Outcome.Win)
            {
                Debug.Log(playerName + " (" + type + ") Has Won against " + collided.playerName + " ("+ collided.getTyping() + ")");
            }
            else if (playRPS(collided.getTyping()) == Outcome.Lose)
            {
                type = Typing.Inert;
                ChangeSprite(Typing.Inert);
            }
                
        }

        Vector2 newDirection = Vector2.Reflect(lastVelocity.normalized, collisionNormal);

        rigidBody.linearVelocity = newDirection * Mathf.Max(moveSpeed, lastVelocity.magnitude);
    }

    
}
