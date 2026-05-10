import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import PriorityBadge from '@/components/PriorityBadge.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import PaginationBar from '@/components/PaginationBar.vue'
import { Priority, TaskItemStatus } from '@/types'

describe('PriorityBadge', () => {
  it.each([
    [Priority.Low,      'Low'],
    [Priority.Medium,   'Medium'],
    [Priority.High,     'High'],
    [Priority.Critical, 'Critical']
  ])('renders label for %s', (priority, label) => {
    const wrapper = mount(PriorityBadge, { props: { priority } })
    expect(wrapper.text()).toBe(label)
  })
})

describe('StatusBadge', () => {
  it.each([
    [TaskItemStatus.Todo,       'To Do'],
    [TaskItemStatus.InProgress, 'In Progress'],
    [TaskItemStatus.Done,       'Done']
  ])('renders label for %s', (status, label) => {
    const wrapper = mount(StatusBadge, { props: { status } })
    expect(wrapper.text()).toBe(label)
  })
})

describe('PaginationBar', () => {
  const baseProps = { page: 1, pageSize: 10, totalCount: 25, totalPages: 3 }

  it('shows correct range text', () => {
    const wrapper = mount(PaginationBar, { props: baseProps })
    expect(wrapper.text()).toContain('1–10 of 25')
  })

  it('Prev button is disabled on first page', () => {
    const wrapper = mount(PaginationBar, { props: baseProps })
    const prev = wrapper.findAll('button')[0]
    expect(prev.attributes('disabled')).toBeDefined()
  })

  it('Next button is enabled when not on last page', () => {
    const wrapper = mount(PaginationBar, { props: baseProps })
    const buttons = wrapper.findAll('button')
    const next = buttons[buttons.length - 1]
    expect(next.attributes('disabled')).toBeUndefined()
  })

  it('emits change event when Next is clicked', async () => {
    const wrapper = mount(PaginationBar, { props: baseProps })
    const buttons = wrapper.findAll('button')
    await buttons[buttons.length - 1].trigger('click')
    expect(wrapper.emitted('change')).toBeTruthy()
    expect(wrapper.emitted('change')![0]).toEqual([2])
  })

  it('Next button is disabled on last page', () => {
    const wrapper = mount(PaginationBar, { props: { ...baseProps, page: 3 } })
    const buttons = wrapper.findAll('button')
    const next = buttons[buttons.length - 1]
    expect(next.attributes('disabled')).toBeDefined()
  })
})
