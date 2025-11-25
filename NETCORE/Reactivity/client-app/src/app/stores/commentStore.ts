import { makeAutoObservable, runInAction } from "mobx";
import * as signalR from "@microsoft/signalr";
import { ChatComment } from "../models/comment";
import { store } from "./store";

export default class CommentStore {
  comments: ChatComment[] | null = [];
  connection: signalR.HubConnection | null = null;

  constructor() {
    makeAutoObservable(this);
  }

  makeSignalRConnection = (activityId: string) => {
    // check if we have an activity selected on the app
    if (store.activityStore.selectedActivity) {
      const thisConnection = new signalR.HubConnectionBuilder()
        .withUrl(
          `http://localhost:5000/comment?activityId=${activityId}&access_token=${store.userStore.user?.token}`
        )
        .withAutomaticReconnect()
        .build();
      runInAction(() => {
        this.connection = thisConnection;
      });
      // start the connection
      this.connection
        ?.start()
        .catch((err) =>
          console.log("Error while starting the signalR connection", err)
        );
      // load the comments on initial connection
      this.connection?.on("onLoadActivities", (data: ChatComment[]) => {
        runInAction(() => {
          data.forEach((el) => {
            el.createdAt = new Date(el.createdAt);
            this.comments?.push(el);
          });
          // this.comments = formattedComments;
        });
      });

      this.connection?.on("onReceiveComment", (data: ChatComment) => {
        runInAction(() => {
          data.createdAt = new Date(data.createdAt);
          this.comments?.unshift(data);
        });
      });
    }
  };

  stopSignalRConnection = () => {
    runInAction(() => {
      this.connection?.stop();
    });
  };

  clearComments = () => {
    runInAction(() => {
      this.comments = [];
      this.stopSignalRConnection();
    });
  };

  sendComment = async (body: string, activityId: string) => {
    await this.connection
      ?.invoke("SendComment", { body: body, activityId: activityId })
      .catch((err) => console.log("Error while sending comment", err));

    // this.connection?.on("onReceiveComment", (data: ChatComment) => {
    //   runInAction(() => {
    //     this.comments?.push(data);
    //   });
    // });
  };
}
