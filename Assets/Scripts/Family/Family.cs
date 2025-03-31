using UnityEngine;

public class Family : MonoBehaviour
{
    public FamilyData data;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Debug.Log(data.familyName);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = data.sprite;
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
