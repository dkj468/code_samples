import { Modal } from "semantic-ui-react";
import { useStore } from "../stores/store";
import { observer } from "mobx-react-lite";

const ModalContainer = observer(() => {
  const { modalStore } = useStore();
  return (
    <Modal onClose={modalStore.closeModal} open={modalStore.isOpen} size="mini">
      <Modal.Content>{modalStore.body}</Modal.Content>
    </Modal>
  );
});

export default ModalContainer;
