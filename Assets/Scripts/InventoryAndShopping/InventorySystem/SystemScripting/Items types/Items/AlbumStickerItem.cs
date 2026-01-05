using UnityEngine;

[CreateAssetMenu(fileName = "AlbumStickerItem", menuName = "Items/Album Sticker")]
public class AlbumStickerItem : Item
{
    [SerializeField] public Sprite albumStickerSprite;
    public enum StampRarity
        {
        common,
        uncommon,
        rare,
    };

}
