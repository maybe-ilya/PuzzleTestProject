using PTP.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PTP.MatchWordBlocks.UI
{
    [RequireComponent(typeof(GameWordView))]
    [RequireComponent(typeof(CanvasGroup))]
    internal sealed class WordBlockView : MonoBehaviour,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler
    {
        [SerializeField]
        private GameWordView _gameWordView;

        [SerializeField]
        private CanvasGroup _canvasGroup;

        private WordBlock _wordBlock;
        private Transform _dragParentTransform, _restParentTransform;
        private WordFieldView _owningField;
        private int _owningFieldPosition;

        public RectTransform RectTransform => transform as RectTransform;
        public WordBlock WordBlock => _wordBlock;
        public int BlockSize => _wordBlock.Length;
        public WordFieldView Owner { get; set; }
        public bool IsFree => Owner == null;
        private float ScaleFactor => transform.lossyScale.x;

        public void Setup(
            WordBlock wordBlock,
            Transform dragParentTransform,
            Transform restParentTransform)
        {
            _wordBlock = wordBlock;
            _dragParentTransform = dragParentTransform;
            _restParentTransform = restParentTransform;

            _gameWordView.SetWord(_wordBlock.Data);
            gameObject.name = $"Word Block {_wordBlock.Data}";
        }

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log($"Start Drag {gameObject.name}");

            _canvasGroup.blocksRaycasts = false;

            transform.SetParent(_dragParentTransform, true);
        }

        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            RectTransform.anchoredPosition += eventData.delta / ScaleFactor;
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            Debug.Log($"Stop Drag {gameObject.name}");

            _canvasGroup.blocksRaycasts = true;

            if (transform.parent != _dragParentTransform)
            {
                return;
            }

            if (!IsFree)
            {
                Owner.RemoveBlock(this);
            }

            transform.SetParent(_restParentTransform, false);
        }

#if UNITY_EDITOR
        private void Reset()
        {
            _gameWordView = GetComponent<GameWordView>();
            _canvasGroup = GetComponent<CanvasGroup>();
        }
#endif
    }
}