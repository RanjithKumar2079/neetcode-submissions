public class MedianFinder {
    // Max-heap implemented using negative priorities
    private readonly PriorityQueue<int, int> _lowerHalf;
    // Min-heap for the upper half
    private readonly PriorityQueue<int, int> _upperHalf;

    public MedianFinder() {
        _lowerHalf = new PriorityQueue<int, int>();
        _upperHalf = new PriorityQueue<int, int>();
    }

    public void AddNum(int num) {
        // Push to max-heap first
        _lowerHalf.Enqueue(num, -num);

        // Ensure every element in _lowerHalf is <= every element in _upperHalf
        if (_upperHalf.Count > 0 && _lowerHalf.Peek() > _upperHalf.Peek()) {
            int moved = _lowerHalf.Dequeue();
            _upperHalf.Enqueue(moved, moved);
        }

        // Balance sizes so _lowerHalf has equal or 1 more element than _upperHalf
        if (_lowerHalf.Count > _upperHalf.Count + 1) {
            int moved = _lowerHalf.Dequeue();
            _upperHalf.Enqueue(moved, moved);
        } else if (_upperHalf.Count > _lowerHalf.Count) {
            int moved = _upperHalf.Dequeue();
            _lowerHalf.Enqueue(moved, -moved);
        }
    }

    public double FindMedian() {
        if (_lowerHalf.Count > _upperHalf.Count) {
            return _lowerHalf.Peek();
        }

        return (_lowerHalf.Peek() + _upperHalf.Peek()) / 2.0;
    }
}
