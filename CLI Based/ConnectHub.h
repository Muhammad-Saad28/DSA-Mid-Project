#ifndef CONNECTHUB_H
#define CONNECTHUB_H

#include "User.h"
#include "Post.h"
#include "Database.h"
#include <string>

using namespace std;

struct FeedQueueNode {
    Post* post;
    FeedQueueNode* next;
    
    FeedQueueNode(Post* p) : post(p), next(nullptr) {}
};

struct HistoryStackNode {
    string action;
    int postId;
    string username;
    string additionalData;
    HistoryStackNode* next;
    
    HistoryStackNode(string act, int id, string uname, string addData = "") 
        : action(act), postId(id), username(uname), additionalData(addData), next(nullptr) {}
};

// NEW: Enhanced navigation stack with bidirectional support
struct NavigationStackNode {
    int postId;
    NavigationStackNode* prev;  // NEW: For bidirectional navigation
    NavigationStackNode* next;
    
    NavigationStackNode(int id) : postId(id), prev(nullptr), next(nullptr) {}
};

class ConnectHub {
private:
    User* users[MAX_USERS];
    Post* posts[MAX_POSTS];
    int userCount;
    int postCount;
    
    FeedQueueNode* feedFront;
    FeedQueueNode* feedRear;
    
    HistoryStackNode* historyTop;
    NavigationStackNode* navCurrent;  // CHANGED: Current position in navigation
    NavigationStackNode* navHead;     // NEW: Head of navigation list
    
    User* currentUser;
    Database database;
    
    void quickSort(Post* arr[], int low, int high);
    int partition(Post* arr[], int low, int high);
    void insertionSort(Post* arr[], int n);
    void rebuildFeedQueue();
    void clearScreen();
    void searchFriends();
    void sortFriends();
    void editPost();
    void navigateFeed();
    void unlikePost();  // NEW: Unlike functionality

public:
    ConnectHub();
    ~ConnectHub();
    
    void run();
    void showMainMenu();
    void userRegistration();
    void userLogin();
    void userDashboard();
    void createPost();
    void deletePost();
    void viewFeed();
    void likePost();
    void unlikePost();  
    void commentOnPost();
    void searchPosts();
    void sortPosts();
    void addFriend();
    void removeFriend();
    void viewFriends();
    void viewProfile();
    void editProfile();
    void undoAction();
};

#endif