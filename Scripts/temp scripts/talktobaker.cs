using UnityEngine;

public class talktobaker : MonoBehaviour
{
    public bool talkedToBaker = false;
    public bool keepBakerAlive = false;

    public void beginTalkToBaker()
    {
        talkedToBaker = true;
    }

    public void dontDestroyBaker()
    {
        keepBakerAlive = true;
    }
}
