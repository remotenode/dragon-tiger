using Firebase;
using Firebase.Messaging;
using UnityEngine;

public class FirebasePush : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                FirebaseMessaging.MessageReceived += OnMessageReceived;
                FirebaseMessaging.TokenReceived += OnTokenReceived;
            }
            else
            {
                Debug.LogError("Could not initialize Firebase: " + dependencyStatus);
            }
        });
    }

    void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Push message received: " + e.Message.Notification.Body);
    }

    void OnTokenReceived(object sender, TokenReceivedEventArgs e)
    {
        Debug.Log("FCM Token: " + e.Token);
    }
}
