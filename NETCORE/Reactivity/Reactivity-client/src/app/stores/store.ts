import { createContext, useContext } from "react";
import ActivityStore from "./ActivityStore";
import { CommonStore } from "./CommonStore";
import IdentityStore from "./IdentityStore";
import ModalStore from "./ModalStore";

interface Store {
  activityStore: ActivityStore;
  commonStore: CommonStore;
  identityStore: IdentityStore;
  modalStore: ModalStore;
}

export const store: Store = {
  activityStore: new ActivityStore(),
  commonStore: new CommonStore(),
  identityStore: new IdentityStore(),
  modalStore: new ModalStore(),
};

export const StoreContext = createContext(store);

export const useStore = () => {
  return useContext(StoreContext);
};
