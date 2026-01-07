using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Playmex.History.Roll
{
    public class ResultColumn : MonoBehaviour
    {
        private int _lastChild => transform.childCount - 1;
        public Tile tile => transform.GetChild(_lastChild).GetComponent<Tile>();

        public void SetTileColor(Color color)
        {
            Tile tile = transform.GetChild(_lastChild).GetComponent<Tile>();
            tile.SetBackgroundColor(color);
        }
        public Tile AddTile(GameObject tile)
        {
            tile.transform.SetAsLastSibling();
            return tile.GetComponent<Tile>();
        }
    }
}