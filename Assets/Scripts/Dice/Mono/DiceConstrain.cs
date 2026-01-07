using UnityEngine;

namespace Playmex.Dice
{
    public class DiceConstrain
    {
        public float radius;
        public float height;
        private LoadedDie[] _dice;
        private Transform _location;
        public DiceConstrain(LoadedDie[] dice, float radius, float height, Transform location)
        {
            _dice = dice;
            _location = location;

            this.radius = radius;
            this.height = height;
        }

        public void Step()
        {
            foreach (LoadedDie die in _dice)
                Solve(die.rb);
        }

        private void Solve(Rigidbody rb)
        {
            rb.isKinematic = true;

            if (rb.transform.position.y < _location.position.y)
            {
                Vector3 pos = rb.transform.position;
                pos.y = _location.position.y;

                rb.MovePosition(pos);
            }
            else if (rb.transform.position.y > _location.position.y + height)
            {
                
            }
        }
    }
}
