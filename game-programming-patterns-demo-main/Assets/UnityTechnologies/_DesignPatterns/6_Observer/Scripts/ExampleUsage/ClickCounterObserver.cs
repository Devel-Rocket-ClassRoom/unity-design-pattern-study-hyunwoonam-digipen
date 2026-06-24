using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.Observer
{
    public class ClickCounterObserver : MonoBehaviour
    {
        [SerializeField] private List<ButtonSubject> subjectsToObserve = new List<ButtonSubject>();

        private readonly Dictionary<ButtonSubject, int> clickCounts = new Dictionary<ButtonSubject, int>();

        private void Awake()
        {
            foreach (ButtonSubject subject in subjectsToObserve)
            {
                if (subject == null)
                {
                    continue;
                }

                if (!clickCounts.ContainsKey(subject))
                {
                    clickCounts.Add(subject, 0);
                }

                subject.Clicked += OnButtonClicked;
            }
        }

        private void OnButtonClicked(ButtonSubject clickedButton)
        {
            if (clickedButton == null)
            {
                return;
            }

            clickCounts[clickedButton]++;
            Debug.Log($"{clickedButton.name} clicked {clickCounts[clickedButton]} time(s).");
        }

        private void OnDestroy()
        {
            foreach (ButtonSubject subject in subjectsToObserve)
            {
                if (subject != null)
                {
                    subject.Clicked -= OnButtonClicked;
                }
            }
        }
    }
}
