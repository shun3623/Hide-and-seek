
public interface IInteractable
{
    // インタラクトするときに表示するテキストを取得するゲッター関数
    string InteractMessage { get; }

    void Interact();
}
