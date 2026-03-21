let selectedSubjectId = null;
let selectedCategoryId = null;
let editingTaskId = null;
let editingCategoryId = null;
let editingSubjectId = null;

document.addEventListener('DOMContentLoaded', async () => {
    await loadCategoriesAndSubjects();
    setupProfileModal();
    setupCategoryModal();
    setupSubjectModal();
    setupTaskModal();
    setupEditCategoryModal();
    setupEditSubjectModal();
    setupEditProfileModal();
});

const loadCategoriesAndSubjects = async () => {
    const categoriesList = document.getElementById('categoriesList');
    categoriesList.innerHTML = '<p>Loading...</p>';

    try {
        const categories = await API.getCategories();
        const subjects = await API.getSubjects();

        categoriesList.innerHTML = '';

        categories.forEach(category => {
            const categoryItem = document.createElement('div');
            categoryItem.className = 'category-item';

            const categoryHeader = document.createElement('div');
            categoryHeader.className = 'category-header';

            const categoryName = document.createElement('div');
            categoryName.className = 'category-name';
            categoryName.style.borderBottom = `2px solid ${category.color}`;
            categoryName.textContent = category.name;

            const categoryActions = document.createElement('div');
            categoryActions.className = 'category-actions';

            const addSubjectBtn = document.createElement('button');
            addSubjectBtn.className = 'btn-add-small';
            addSubjectBtn.textContent = '+';
            addSubjectBtn.title = 'Add subject';
            addSubjectBtn.addEventListener('click', (e) => {
                e.stopPropagation();
                openSubjectModal(category.id);
            });

            const editCategoryBtn = document.createElement('button');
            editCategoryBtn.className = 'btn-edit-small';
            editCategoryBtn.textContent = '✎';
            editCategoryBtn.title = 'Edit category';
            editCategoryBtn.addEventListener('click', (e) => {
                e.stopPropagation();
                openEditCategoryModal(category.id, category.name, category.color);
            });

            const deleteCategoryBtn = document.createElement('button');
            deleteCategoryBtn.className = 'btn-delete-small';
            deleteCategoryBtn.textContent = '✕';
            deleteCategoryBtn.title = 'Delete category';
            deleteCategoryBtn.addEventListener('click', async (e) => {
                e.stopPropagation();
                if (confirm('Delete this category? All subjects will be deleted too.')) {
                    try {
                        await API.deleteCategory(category.id);
                        await loadCategoriesAndSubjects();
                    } catch (error) {
                        alert('Failed to delete category: ' + error.message);
                    }
                }
            });

            categoryActions.appendChild(addSubjectBtn);
            categoryActions.appendChild(editCategoryBtn);
            categoryActions.appendChild(deleteCategoryBtn);

            categoryHeader.appendChild(categoryName);
            categoryHeader.appendChild(categoryActions);
            categoryItem.appendChild(categoryHeader);

            const categorySubjects = subjects.filter(s => s.categoryId === category.id);

            if (categorySubjects.length > 0) {
                const subjectsList = document.createElement('div');
                subjectsList.className = 'subjects-list';

                categorySubjects.forEach(subject => {
                    const subjectWrapper = document.createElement('div');
                    subjectWrapper.className = 'subject-item-wrapper';

                    const subjectItem = document.createElement('div');
                    subjectItem.className = 'subject-item';
                    subjectItem.textContent = subject.name;
                    subjectItem.addEventListener('click', () => {
                        selectSubject(subject.id, subjectItem);
                    });

                    const subjectActions = document.createElement('div');
                    subjectActions.className = 'subject-actions';

                    const editSubjectBtn = document.createElement('button');
                    editSubjectBtn.className = 'btn-edit-tiny';
                    editSubjectBtn.textContent = '✎';
                    editSubjectBtn.title = 'Edit subject';
                    editSubjectBtn.addEventListener('click', (e) => {
                        e.stopPropagation();
                        openEditSubjectModal(subject.id, subject.name);
                    });

                    const deleteSubjectBtn = document.createElement('button');
                    deleteSubjectBtn.className = 'btn-delete-tiny';
                    deleteSubjectBtn.textContent = '✕';
                    deleteSubjectBtn.title = 'Delete subject';
                    deleteSubjectBtn.addEventListener('click', async (e) => {
                        e.stopPropagation();
                        if (confirm('Delete this subject? All tasks will be deleted too.')) {
                            try {
                                await API.deleteSubject(subject.id);
                                await loadCategoriesAndSubjects();
                            } catch (error) {
                                alert('Failed to delete subject: ' + error.message);
                            }
                        }
                    });

                    subjectActions.appendChild(editSubjectBtn);
                    subjectActions.appendChild(deleteSubjectBtn);

                    subjectWrapper.appendChild(subjectItem);
                    subjectWrapper.appendChild(subjectActions);
                    subjectsList.appendChild(subjectWrapper);
                });

                categoryItem.appendChild(subjectsList);
            }

            categoriesList.appendChild(categoryItem);
        });
    } catch (error) {
        console.error('Error loading categories:', error);
        categoriesList.innerHTML = '<p>Error loading categories</p>';
    }
};

const selectSubject = (subjectId, element) => {
    document.querySelectorAll('.subject-item').forEach(item => {
        item.classList.remove('active');
    });
    element.classList.add('active');
    selectedSubjectId = subjectId;
    loadTasks(subjectId);
};

const loadTasks = async (subjectId) => {
    const tasksContainer = document.getElementById('tasksContainer');
    tasksContainer.innerHTML = '<p>Loading tasks...</p>';

    try {
        const tasks = await API.getTasksBySubject(subjectId);
        tasksContainer.innerHTML = '';

        const subjectName = document.querySelector('.subject-item.active')?.textContent || 'Subject';
        
        const header = document.createElement('div');
        header.className = 'tasks-header';

        const title = document.createElement('h2');
        title.textContent = subjectName;

        const addTaskBtn = document.createElement('button');
        addTaskBtn.className = 'btn-primary-small';
        addTaskBtn.textContent = '+ Add Task';
        addTaskBtn.addEventListener('click', () => {
            openTaskModal(null);
        });

        header.appendChild(title);
        header.appendChild(addTaskBtn);
        tasksContainer.appendChild(header);

        // if (tasks.length === 0) {
        //     tasksContainer.innerHTML += '<p class="no-tasks">No tasks yet</p>';
        //     tasksContainer.insertBefore(header, tasksContainer.firstChild);
        //     return;
        // }

        if (tasks.length === 0) {
            const noTasks = document.createElement('p');
            noTasks.className = 'no-tasks';
            noTasks.textContent = 'No tasks yet';
            tasksContainer.appendChild(noTasks); 
            return;
        }

        tasks.forEach(task => {
            const taskItem = document.createElement('div');
            taskItem.className = 'task-item';
            taskItem.style.borderLeftColor = getStatusColor(task.status);

            const isCompleted = task.status === 'Completed';
            
            taskItem.innerHTML = `
                <div class="task-header">
                    <div class="task-checkbox">
                        <input 
                            type="checkbox" 
                            ${isCompleted ? 'checked' : ''} 
                            data-task-id="${task.id}"
                            class="task-check"
                        >
                    </div>
                    <div class="task-content" style="text-decoration: ${isCompleted ? 'line-through' : 'none'}; opacity: ${isCompleted ? '0.6' : '1'};">
                        <div class="task-title">${task.title}</div>
                        <div class="task-status ${task.status.toLowerCase()}">${task.status}</div>
                    </div>
                    <div class="task-actions">
                        <button class="btn-edit" data-task-id="${task.id}" title="Edit">✎</button>
                        <button class="btn-delete" data-task-id="${task.id}" title="Delete">✕</button>
                    </div>
                </div>
                <div class="task-description">${task.description || 'No description'}</div>
                <div class="task-deadline">Due: ${formatDate(task.deadline)}</div>
            `;

            const checkbox = taskItem.querySelector('.task-check');
            checkbox.addEventListener('change', async (e) => {
                const newStatus = e.target.checked ? 'Completed' : 'Pending';
                await updateTaskStatus(task.id, newStatus);
            });

            const editBtn = taskItem.querySelector('.btn-edit');
            editBtn.addEventListener('click', async () => {
                openTaskModal(task.id);
            });

            const deleteBtn = taskItem.querySelector('.btn-delete');
            deleteBtn.addEventListener('click', async () => {
                if (confirm('Are you sure you want to delete this task?')) {
                    await deleteTask(task.id);
                }
            });

            tasksContainer.appendChild(taskItem);
        });
    } catch (error) {
        console.error('Error loading tasks:', error);
        tasksContainer.innerHTML = '<p>Error loading tasks</p>';
    }
};

const updateTaskStatus = async (taskId, newStatus) => {
    try {
        await API.updateTask(taskId, { status: newStatus });
        await loadTasks(selectedSubjectId);
    } catch (error) {
        console.error('Error updating task:', error);
        alert('Failed to update task');
    }
};

const deleteTask = async (taskId) => {
    try {
        await API.deleteTask(taskId);
        await loadTasks(selectedSubjectId);
    } catch (error) {
        console.error('Error deleting task:', error);
        alert('Failed to delete task');
    }
};

const setupCategoryModal = () => {
    const modal = document.getElementById('categoryModal');
    const form = document.getElementById('categoryForm');
    const addBtn = document.getElementById('addCategoryBtn');
    const closeBtn = modal.querySelector('.close');

    addBtn.addEventListener('click', () => {
        form.reset();
        modal.classList.remove('hidden');
    });

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const name = document.getElementById('categoryName').value;
        const color = document.getElementById('categoryColor').value;

        try {
            await API.createCategory(name, color);  
            modal.classList.add('hidden');
            await loadCategoriesAndSubjects();
        } catch (error) {
            console.error('Error creating category:', error);
            alert('Failed to create category: ' + error.message);
        }
    });
};

const setupEditCategoryModal = () => {
    const modal = document.getElementById('editCategoryModal');
    if (!modal) return;
    
    const form = document.getElementById('editCategoryForm');
    const closeBtn = modal.querySelector('.close');

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
        editingCategoryId = null;
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
            editingCategoryId = null;
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const name = document.getElementById('editCategoryName').value;
        const color = document.getElementById('editCategoryColor').value;

        try {
            await API.updateCategory(editingCategoryId, name, color);
            modal.classList.add('hidden');
            editingCategoryId = null;
            await loadCategoriesAndSubjects();
        } catch (error) {
            console.error('Error updating category:', error);
            alert('Failed to update category: ' + error.message);
        }
    });
};

const openEditCategoryModal = (categoryId, name, color) => {
    const modal = document.getElementById('editCategoryModal');
    if (!modal) {
        alert('Edit category modal not found');
        return;
    }
    
    editingCategoryId = categoryId;
    document.getElementById('editCategoryName').value = name;
    document.getElementById('editCategoryColor').value = color;
    modal.classList.remove('hidden');
};

const setupSubjectModal = () => {
    const modal = document.getElementById('subjectModal');
    const form = document.getElementById('subjectForm');
    const closeBtn = modal.querySelector('.close');

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const name = document.getElementById('subjectName').value;

        if (!selectedCategoryId) {
            alert('Please select a category first');
            return;
        }

        try {
            await API.createSubject(name, selectedCategoryId);
            modal.classList.add('hidden');
            await loadCategoriesAndSubjects();
        } catch (error) {
            console.error('Error creating subject:', error);
            alert('Failed to create subject: ' + error.message);
        }
    });
};

const setupEditSubjectModal = () => {
    const modal = document.getElementById('editSubjectModal');
    if (!modal) return;
    
    const form = document.getElementById('editSubjectForm');
    const closeBtn = modal.querySelector('.close');

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
        editingSubjectId = null;
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
            editingSubjectId = null;
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const name = document.getElementById('editSubjectName').value;

        try {
            await API.updateSubject(editingSubjectId, name);
            modal.classList.add('hidden');
            editingSubjectId = null;
            await loadCategoriesAndSubjects();
        } catch (error) {
            console.error('Error updating subject:', error);
            alert('Failed to update subject: ' + error.message);
        }
    });
};

const openSubjectModal = (categoryId) => {
    selectedCategoryId = categoryId;
    const modal = document.getElementById('subjectModal');
    const form = document.getElementById('subjectForm');
    form.reset();
    modal.classList.remove('hidden');
};

const openEditSubjectModal = (subjectId, name) => {
    const modal = document.getElementById('editSubjectModal');
    if (!modal) {
        alert('Edit subject modal not found');
        return;
    }
    
    editingSubjectId = subjectId;
    document.getElementById('editSubjectName').value = name;
    modal.classList.remove('hidden');
};

const setupTaskModal = () => {
    const modal = document.getElementById('taskModal');
    const form = document.getElementById('taskForm');
    const closeBtn = modal.querySelector('.close');

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
        editingTaskId = null;
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
            editingTaskId = null;
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        if (!selectedSubjectId) {
            alert('Please select a subject first');
            return;
        }

        const title = document.getElementById('taskTitle').value;
        const description = document.getElementById('taskDescription').value;
        const deadline = document.getElementById('taskDeadline').value;

        try {
            if (editingTaskId) {
                await API.updateTask(editingTaskId, {
                    title,
                    description,
                    deadline
                });
            } else {
                await API.createTask(
                    title,
                    description,
                    selectedSubjectId,
                    deadline
                );
            }

            modal.classList.add('hidden');
            editingTaskId = null;
            await loadTasks(selectedSubjectId);
        } catch (error) {
            console.error('Error saving task:', error);
            alert('Failed to save task: ' + error.message);
        }
    });
};

const openTaskModal = async (taskId) => {
    const modal = document.getElementById('taskModal');
    const form = document.getElementById('taskForm');
    const titleEl = document.getElementById('taskModalTitle');
    const submitBtn = document.getElementById('taskSubmitBtn');

    form.reset();

    if (taskId) {
        editingTaskId = taskId;
        titleEl.textContent = 'Edit Task';
        submitBtn.textContent = 'Update Task';

        try {
            const task = await API.getTask(taskId);
            document.getElementById('taskTitle').value = task.title;
            document.getElementById('taskDescription').value = task.description || '';
            
            const date = new Date(task.deadline);
            const formattedDate = date.toISOString().slice(0, 16);
            document.getElementById('taskDeadline').value = formattedDate;
        } catch (error) {
            console.error('Error loading task:', error);
            alert('Failed to load task');
            return;
        }
    } else {
        editingTaskId = null;
        titleEl.textContent = 'Add Task';
        submitBtn.textContent = 'Add Task';
    }

    modal.classList.remove('hidden');
};

const setupProfileModal = () => {
    const profileBtn = document.getElementById('profileBtn');
    const profileModal = document.getElementById('profileModal');
    const closeBtn = profileModal.querySelector('.close');
    const logoutBtn = document.getElementById('logoutBtn');

    profileBtn.addEventListener('click', () => {
        profileModal.classList.remove('hidden');
        displayProfileInfo();
    });

    closeBtn.addEventListener('click', () => {
        profileModal.classList.add('hidden');
    });

    logoutBtn.addEventListener('click', () => {
        API.logout();
        window.location.href = 'index.html';
    });
};

const displayProfileInfo = () => {
    const profileInfo = document.getElementById('profileInfo');
    const currentUser = localStorage.getItem('currentUser');

    if (currentUser) {
        const user = JSON.parse(currentUser);
        profileInfo.innerHTML = `
            <p><strong>Name:</strong> ${user.firstName} ${user.lastName}</p>
            <p><strong>Username:</strong> ${user.username}</p>
            <p><strong>Email:</strong> ${user.email}</p>
            <button id="editProfileBtn" class="btn-primary" style="margin-top: 15px;">Edit Profile</button>
        `;
        
        const editProfileBtn = document.getElementById('editProfileBtn');
        if (editProfileBtn) {
            editProfileBtn.addEventListener('click', () => {
                const modal = document.getElementById('profileModal');
                modal.classList.add('hidden');
                openEditProfileModal();
            });
        }
    }
};

const openEditProfileModal = () => {
    const modal = document.getElementById('editProfileModal');
    if (!modal) {
        alert('Edit profile modal not found');
        return;
    }

    const currentUser = JSON.parse(localStorage.getItem('currentUser'));
    document.getElementById('editFirstName').value = currentUser.firstName;
    document.getElementById('editLastName').value = currentUser.lastName;
    document.getElementById('editUsername').value = currentUser.username;
    
    modal.classList.remove('hidden');
};

const setupEditProfileModal = () => {
    const modal = document.getElementById('editProfileModal');
    if (!modal) return;

    const form = document.getElementById('editProfileForm');
    const closeBtn = modal.querySelector('.close');

    closeBtn.addEventListener('click', () => {
        modal.classList.add('hidden');
    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.add('hidden');
        }
    });

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const firstName = document.getElementById('editFirstName').value;
        const lastName = document.getElementById('editLastName').value;
        const username = document.getElementById('editUsername').value;

        try {
            await API.updateProfile(firstName, lastName, username);
            modal.classList.add('hidden');
            // Otvori profile modal sa novim podacima
            const profileModal = document.getElementById('profileModal');
            profileModal.classList.remove('hidden');
            displayProfileInfo();
        } catch (error) {
            console.error('Error updating profile:', error);
            alert('Failed to update profile: ' + error.message);
        }
    });
};

const formatDate = (dateString) => {
    const options = { year: 'numeric', month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit' };
    return new Date(dateString).toLocaleDateString(undefined, options);
};

const getStatusColor = (status) => {
    const colors = {
        'Completed': '#27ae60',
        'Pending': '#f39c12',
        'Upcoming': '#3498db',
        'Overdue': '#e74c3c'
    };
    return colors[status] || '#95a5a6';
};