using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // ‰¹‚ª”­¶‚µ‚½ˆÊ’u‚ğA“G‚É‹³‚¦‚éŠÖ”
    public static void EmitSound(Vector3 soundPosition, float range)
    {
        // ƒV[ƒ“ã‚Ì“G‚ğ’T‚µ‚Äæ“¾‚·‚é
        EnemyPatrol enemy = Object.FindFirstObjectByType<EnemyPatrol>();

        // “G‚ª‘¶İ‚µ‚Ä‚¢‚éê‡‚Ì‚İˆ—
        if(enemy != null)
        {
            // “G‚Æ‚Ì‹——£‚ğŒvZ
            float distance = Vector3.Distance(soundPosition, enemy.transform.position);
            
            // ”ÍˆÍ“à‚È‚çA“G‚Éu‰¹‚ÌˆÊ’uv‚ğ“`‚¦‚é
            if (distance <= range) enemy.OnHearSound(soundPosition);
        }
    }
}
