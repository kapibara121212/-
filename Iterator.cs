using System;
using System.Collections;
using System.Collections.Generic;

namespace Patterns
{
    abstract class Iterator : IEnumerator
    {
        object IEnumerator.Current => Current();
        public abstract int Key();
        public abstract object Current();
        public abstract bool MoveNext();
        public abstract void Reset();
    }

    abstract class IteratorAggregate : IEnumerable
    {
        public abstract IEnumerator GetEnumerator();
    }

    class AlphabeticalOrderIterator : Iterator
    {
        private WordsCollection _collection;
        private int _position = -1;
        private bool _reverse = false;

        public AlphabeticalOrderIterator(WordsCollection collection, bool reverse = false)
        {
            _collection = collection;
            _reverse = reverse;
            if (reverse) _position = collection.getItems().Count;
        }

        public override object Current() => _collection.getItems()[_position];
        public override int Key() => _position;
        public override bool MoveNext()
        {
            int updatedPosition = _position + (_reverse ? -1 : 1);
            if (updatedPosition >= 0 && updatedPosition < _collection.getItems().Count)
            {
                _position = updatedPosition;
                return true;
            }
            return false;
        }
        public override void Reset() => _position = _reverse ? _collection.getItems().Count : -1;
    }

    class WordsCollection : IteratorAggregate
    {
        List<string> _collection = new List<string>();
        public List<string> getItems() => _collection;
        public void AddItem(string item) => _collection.Add(item);
        public override IEnumerator GetEnumerator() => new AlphabeticalOrderIterator(this);
    }
}