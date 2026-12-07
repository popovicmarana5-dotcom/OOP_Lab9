using System;
using System.Collections;
using System.Collections.Generic;

namespace OOPLab9
{
    public class Zoo : IEnumerable<Animal>
    {
        private readonly Animal[] _animals;

        public Zoo(Animal[] animals) => _animals = animals;

        public void SortByWeight() => Array.Sort(_animals);

        public void SortByWeightAndHeight() => Array.Sort(_animals, new AnimalWeightAndHeightComparer());

        public IEnumerator<Animal> GetEnumerator()
        {
            for (int i = 0; i < _animals.Length; i++)
                yield return _animals[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
