using UnityEngine;
using System.Collections;
using Playmex.Cloth.Dice;

namespace Playmex.Dice
{
    public class LoadedDie : MonoBehaviour
    {
        public Transform[] faces;
        public Vector3 loadVector = new Vector3(0, 1, 0);
        public bool isActive = false;
        private Rigidbody _rigidbody;
        private bool _isLoaded = false;
        private int _face = 0;
        public int value => _face;
        public bool isLoaded => _isLoaded;
        public Rigidbody rb => _rigidbody;
        private DiceContainer _diceContainer;
    
        public void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _diceContainer = GetComponentInParent<DiceContainer>();
        }

        public void StartLoad(int face)
        {
            _isLoaded = true;
            StartCoroutine(Load(face));
        }
        public void StopLoad()
        {
            _isLoaded = false;
        }
        private int GetOpositeFace(int face)
        {
            switch (face)
            {
                case 1: return 6;
                case 2: return 4;
                case 3: return 5;
                case 4: return 2;
                case 5: return 3;
                case 6: return 1;
            }
            return -1;
        }
        private IEnumerator Load(int face)
        {
            while (_isLoaded)
            {
                Vector3 weightPosition = faces[face - 1].position - transform.position;
                Vector3 opositeWeightPosition = faces[GetOpositeFace(face) - 1].position - transform.position;
                Debug.DrawRay(transform.position, opositeWeightPosition * 10, Color.blue, 0.1f);
                _rigidbody.AddForceAtPosition(loadVector, weightPosition, ForceMode.Force);
                _rigidbody.AddForceAtPosition(-loadVector, opositeWeightPosition, ForceMode.Force);
                yield return new WaitForFixedUpdate();
            }
        }
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Die"))
            {
                LoadedDie die = other.gameObject.GetComponent<LoadedDie>();
                if (die != null)
                {
                    die.rb.AddForce((other.transform.position - transform.position).normalized * .01f, ForceMode.Impulse);
                    die.rb.AddTorque(die.rb.angularVelocity * -2.35f, ForceMode.Impulse);
                }
            }
            GetComponent<AudioSource>().PlayOneShot(_diceContainer.GetHitSound());
        }
        private void OnCollisionStay(Collision other)
        {
            if (Input.GetKey(KeyCode.Space) || _isLoaded || !isActive)
                return;
            if (other.gameObject.CompareTag("Jumper"))
            {
                rb.AddForce(Vector3.up * .8f, ForceMode.VelocityChange);
                rb.AddTorque(rb.angularVelocity * 2.35f, ForceMode.Impulse);
            }
        }
    }
}
