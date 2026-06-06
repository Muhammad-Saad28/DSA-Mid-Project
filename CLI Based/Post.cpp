#include "Post.h"
#include <iostream>
#include <iomanip>

Post::Post(int id, string uname, string cnt) 
    : postId(id), username(uname), content(cnt), likes(0), commentsHead(nullptr) {
    timestamp = time(0);
}

Post::~Post() {
    Comment* current = commentsHead;
    while (current != nullptr) {
        Comment* temp = current;
        current = current->next;
        delete temp;
    }
}

int Post::getPostId() {
    return postId;
}

string Post::getUsername() {
    return username;
}

string Post::getContent() {
    return content;
}

void Post::setContent(string newContent) {
    content = newContent;
}

time_t Post::getTimestamp() {
    return timestamp;
}

int Post::getLikes() {
    return likes;
}

Comment* Post::getCommentsHead() {
    return commentsHead;
}

void Post::likePost() {
    likes++;
}

// NEW: Unlike functionality
void Post::unlikePost() {
    if (likes > 0) {
        likes--;
    }
}

void Post::addComment(string username, string comment) {
    Comment* newComment = new Comment(username, comment);
    newComment->next = commentsHead;
    commentsHead = newComment;
}

void Post::displayComments() {
    if (commentsHead == nullptr) {
        cout << "No comments yet!" << endl;
        return;
    }
    
    cout << "Comments:" << endl;
    Comment* current = commentsHead;
    int count = 1;
    while (current != nullptr) {
        cout << "  " << count << ". " << current->username << ": " << current->content << endl;
        current = current->next;
        count++;
    }
}

void Post::displayPost() {
    cout << "Post ID: " << postId << endl;
    cout << "User: " << username << endl;
    cout << "Content: " << content << endl;
    cout << "Likes: " << likes << endl;
    
    char* timeStr = ctime(&timestamp);
    cout << "Posted: " << timeStr;
    
    displayComments();
    cout << "------------------------" << endl;
}