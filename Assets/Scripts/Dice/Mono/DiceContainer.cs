using System.Collections.Generic;
using UnityEngine;
using Playmex.Dice;

namespace Playmex.Cloth.Dice
{
    public class DiceContainer : MonoBehaviour
    {
        public float radius = 0.5f;
        public float force = 0.35f;
        public float torqueForce = 0.35f;
        [SerializeField] private Transform pivot;
        [SerializeField] private List<LoadedDie> dice;
        [SerializeField] private List<AudioClip> hits;

        public AudioClip GetHitSound()
        {
            return hits[Random.Range(0, hits.Count)];
        }
        public void LoadDice(int[] rolls)
        {
            for (int i = 0; i < dice.Count; i++)
            {
                dice[i].StartLoad(rolls[i]);
            }
        }
        public void UnloadDice()
        {
            for (int i = 0; i < dice.Count; i++)
            {
                dice[i].StopLoad();
            }
        }
        public void RollDice(){
            foreach (var die in dice)
            {
                die.isActive = true;
            }
        }
        public void StopRollDice(){
            foreach (var die in dice)
            {
                die.isActive = false;
            }
        }
        private void FixedUpdate()
        {
            foreach (LoadedDie die in dice)
            {
                float distance = Vector3.Distance(die.transform.position, pivot.position);

                if(distance > radius)
                {
                    die.rb.AddForce((pivot.position - die.transform.position).normalized * force, ForceMode.VelocityChange);
                    die.rb.AddTorque((die.transform.position - pivot.position).normalized * torqueForce, ForceMode.Impulse);
                }
            }
        }
    }
}
