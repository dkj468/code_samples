import { makeAutoObservable } from "mobx";

export default class ModalStore {
  isOpen: boolean = false;
  body: JSX.Element | undefined;

  constructor() {
    makeAutoObservable(this);
  }

  openModal = (body: JSX.Element | undefined) => {
    this.setIsOpen(true);
    this.setBody(body);
  };

  setIsOpen = (val: boolean) => {
    this.isOpen = val;
  };

  setBody = (body: JSX.Element | undefined) => {
    this.body = body;
  };

  closeModal = () => {
    this.setIsOpen(false);
    this.setBody(undefined);
  };
}
