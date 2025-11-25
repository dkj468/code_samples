import { makeAutoObservable, reaction } from "mobx";
import { ServerError } from "../models/serverError";

export class CommonStore {
  error: ServerError | null = null;
  token: string | null = localStorage.getItem("jwt");
  appLoaded: boolean = false;

  constructor() {
    makeAutoObservable(this);

    // it reacts only when token changes -- NOT when token is initilaized for the first time ---- > localStorage.getItem("jwt");
    // its different to Autorun which runs when store is initialized
    reaction(
      () => this.token,
      (token) => {
        if (token) {
          localStorage.setItem("jwt", token);
        } else {
          localStorage.removeItem("jwt");
        }
      }
    );
  }

  setServerError(error: ServerError | null) {
    this.error = error;
  }

  setToken = (token: string | null) => {
    this.token = token;
  };

  setAppLoaded = () => {
    this.appLoaded = true;
  };
}
