import {
  action,
  computed,
  makeObservable,
  observable,
  runInAction,
} from "mobx";
import { LoginUser, User, UserFormValue } from "../models/user";
import agent from "../api/agent";
import { store } from "./store";
import { router } from "../router/Routes";

export default class IdentityStore {
  user: User | undefined = undefined;
  constructor() {
    makeObservable(this, {
      user: observable,
      login: action,
      logout: action,
      isLoggedIn: computed,
    });
  }

  login = async (user: LoginUser) => {
    try {
      const loggedInUser = await agent.Accounts.login(user);
      store.commonStore.setToken(loggedInUser.token);
      runInAction(() => {
        this.user = loggedInUser;
      });
      router.navigate("/activities");
      store.modalStore.closeModal();
      console.log(loggedInUser);
    } catch (err) {
      throw err;
    }
  };

  logout = () => {
    store.commonStore.setToken(null);
    this.user = undefined;
    router.navigate("/");
  };

  register = async (user: UserFormValue) => {
    try {
      const newUser = await agent.Accounts.register(user);
      store.commonStore.setToken(newUser.token);
      runInAction(() => {
        this.user = newUser;
      });
      router.navigate("/activities");
      store.modalStore.closeModal();
    } catch (err) {
      console.log("💥💥 " + err);
      throw err;
    }
  };

  getUser = async () => {
    try {
      const user = await agent.Accounts.currentUser();
      runInAction(() => (this.user = user));
    } catch (error) {
      console.log(error);
    }
  };

  get isLoggedIn() {
    return !!this.user;
  }
}
