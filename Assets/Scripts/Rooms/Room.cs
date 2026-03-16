// using UnityEngine;

// public class Room : MonoBehaviour
// {
//     [SerializeField] private GameObject[] enemies;
//     private Vector3[] initialPosition;

//     private void Awake()
//     {
//         //Save the initial positions of the enemies
//         initialPosition = new Vector3[enemies.Length];
//         for (int i = 0; i < enemies.Length; i++)
//         {
//             if(enemies[i] != null)
//                 initialPosition[i] = enemies[i].transform.position;
//         }

//         //Deactivate rooms
//         if (transform.GetSiblingIndex() != 0)
//             ActivateRoom(false);
//     }
//     public void ActivateRoom(bool _status)
//     {
//         //Activate/deactivate enemies
//         for (int i = 0; i < enemies.Length; i++)
//         {
//             if (enemies[i] != null)
//             {
//                 enemies[i].SetActive(_status);
//                 enemies[i].transform.position = initialPosition[i];
//             }
//         }
//     }
// }


// gpt
using UnityEngine;

public class Room : MonoBehaviour
    {   
    [SerializeField] private GameObject[] traps;
    [SerializeField] private GameObject[] enemies;
    private Vector3[] initialPosition;

    private AudioSource[] roomAudioSources;

    private void Awake()
    {
        // Save enemy positions
        initialPosition = new Vector3[enemies.Length];
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
                initialPosition[i] = enemies[i].transform.position;
        }

        // Get all AudioSources inside this room
        roomAudioSources = GetComponentsInChildren<AudioSource>();

        // Deactivate rooms except first
        // if (transform.GetSiblingIndex() != 0)
        //     ActivateRoom(false);

        //=======gpt=======
        if (transform.GetSiblingIndex() != 0)
        {
            ActivateRoom(false);
        }
        else
        {
            ActivateRoom(true);
        }
    }
    
    public void ActivateRoom(bool _status)
    {
        // Enemies
        // for (int i = 0; i < enemies.Length; i++)
        // {
        //     if (enemies[i] != null)
        //     {
        //         enemies[i].SetActive(_status);
        //         enemies[i].transform.position = initialPosition[i];
        //     }
        // }

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                enemies[i].SetActive(_status);

                if (_status)
                    enemies[i].transform.position = initialPosition[i];
            }
        }

        // Traps
        // for (int i = 0; i < traps.Length; i++)
        // {
        //     if (traps[i] != null)
        //     {
        //         traps[i].SetActive(_status);
        //     }
        // }

        for (int i = 0; i < traps.Length; i++)
        {
            if (traps[i] != null)
            {
                Behaviour trapScript = traps[i].GetComponent<Behaviour>();

                if (trapScript != null)
                    trapScript.enabled = _status;
            }
        }

        // AUDIO (this is the optimization)
        foreach (AudioSource audio in roomAudioSources)
        {
            audio.mute = !_status;
        }


    //=======realcode=======


    // public void ActivateRoom(bool _status)
    //     {
    //         // Enemies
    //         for (int i = 0; i < enemies.Length; i++)
    //         {
    //             if (enemies[i] != null)
    //             {
    //                 enemies[i].SetActive(_status);
    //                 enemies[i].transform.position = initialPosition[i];
    //             }
    //         }

    //         // Traps
    //         for (int i = 0; i < traps.Length; i++)
    //         {
    //             if (traps[i] != null)
    //             {
    //                 traps[i].SetActive(_status);
    //             }
    //         }
    //     }

    //=======realcode=======
}
}